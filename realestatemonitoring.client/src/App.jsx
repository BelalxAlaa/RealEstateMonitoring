import { useEffect, useState } from 'react';
import './App.css';

function App() {
    const [activeTab, setActiveTab] = useState('clients');
    const [clients, setClients] = useState([]);
    const [projects, setProjects] = useState([]);
    const [loading, setLoading] = useState(false);
    const [selectedItem, setSelectedItem] = useState(null);
    const [showForm, setShowForm] = useState(false);
    const [formData, setFormData] = useState({});
    const [formError, setFormError] = useState(null);

    useEffect(() => {
        if (activeTab === 'clients') {
            fetchClients();
        } else {
            fetchProjects();
        }
    }, [activeTab]);

    const fetchClients = async () => {
        setLoading(true);
        try {
            const response = await fetch('api/clients');
            if (response.ok) {
                const data = await response.json();
                setClients(data);
            }
        } catch (error) {
            console.error('Error fetching clients:', error);
        } finally {
            setLoading(false);
        }
    };

    const fetchProjects = async () => {
        setLoading(true);
        try {
            const response = await fetch('api/projects');
            if (response.ok) {
                const data = await response.json();
                setProjects(data);
            }
        } catch (error) {
            console.error('Error fetching projects:', error);
        } finally {
            setLoading(false);
        }
    };

    const handleAddNew = () => {
        setSelectedItem(null);
        setFormData(activeTab === 'clients' ? {
            firstName: '',
            middleName: '',
            lastName: '',
            address: '',
            phoneNumber1: '',
            phoneNumber2: '',
            emailAddress: ''
        } : {
            name: '',
            startDate: new Date().toISOString().split('T')[0],
            budget: '',
            description: '',
            clientId: ''
        });
        setShowForm(true);
    };

    const handleSelectItem = (item) => {
        setSelectedItem(item);
        setShowForm(false);
    };

    const handleEdit = (item) => {
        setSelectedItem(item);

        // Handle date conversion for projects
        if (activeTab === 'projects' && item.startDate) {
            const dateObj = new Date(item.startDate);
            const dateStr = dateObj.toISOString().split('T')[0];
            setFormData({
                ...item,
                startDate: dateStr
            });
        } else {
            setFormData(item);
        }

        setShowForm(true);
    };

    const handleDelete = async (id) => {
        if (window.confirm('Are you sure you want to delete this item?')) {
            try {
                const endpoint = activeTab === 'clients' ? `api/clients/${id}` : `api/projects/${id}`;
                const response = await fetch(endpoint, { method: 'DELETE' });
                if (response.ok) {
                    if (activeTab === 'clients') {
                        fetchClients();
                    } else {
                        fetchProjects();
                    }
                    setSelectedItem(null);
                }
            } catch (error) {
                console.error('Error deleting item:', error);
            }
        }
    };

    const handleSave = async () => {
        // Reset error
        setFormError(null);

        // Validate required fields
        if (activeTab === 'projects') {
            if (!formData.name || formData.name.trim() === '') {
                setFormError('Project name is required');
                return;
            }
            if (!formData.clientId) {
                setFormError('Please select a client');
                return;
            }
            // Check for duplicate project name (frontend validation)
            const duplicateProject = projects.find(p => 
                p.name.toLowerCase() === formData.name.trim().toLowerCase() && 
                p.id !== (formData.id || -1) // Exclude current project if editing
            );
            if (duplicateProject) {
                setFormError('A project with this name already exists. Please use a different name');
                return;
            }
        } else {
            if (!formData.firstName || formData.firstName.trim() === '') {
                setFormError('First name is required');
                return;
            }
            if (!formData.middleName || formData.middleName.trim() === '') {
                setFormError('Middle name is required');
                return;
            }
            if (!formData.lastName || formData.lastName.trim() === '') {
                setFormError('Last name is required');
                return;
            }
            if (!formData.address || formData.address.trim() === '') {
                setFormError('Address is required');
                return;
            }
            if (!formData.phoneNumber1 || formData.phoneNumber1.trim() === '') {
                setFormError('Phone number 1 is required');
                return;
            }
            if (!formData.emailAddress || formData.emailAddress.trim() === '') {
                setFormError('Email address is required');
                return;
            }
        }

        try {
            const method = selectedItem ? 'PUT' : 'POST';
            const endpoint = activeTab === 'clients'
                ? selectedItem ? `api/clients/${selectedItem.id}` : 'api/clients'
                : selectedItem ? `api/projects/${selectedItem.id}` : 'api/projects';

            let dataToSend = formData;

            // Convert date to ISO format for projects
            if (activeTab === 'projects' && dataToSend.startDate) {
                const dateStr = typeof dataToSend.startDate === 'string' 
                    ? dataToSend.startDate 
                    : new Date(dataToSend.startDate).toISOString().split('T')[0];

                const trimmedBudget = dataToSend.budget?.trim();
                const trimmedDescription = dataToSend.description?.trim();

                dataToSend = {
                    ...dataToSend,
                    startDate: new Date(`${dateStr}T00:00:00Z`).toISOString(),
                    clientId: parseInt(dataToSend.clientId),
                    budget: trimmedBudget ? parseFloat(trimmedBudget) : null,
                    description: trimmedDescription ? trimmedDescription : null
                };
            }

            console.log('Sending request:', { method, endpoint, data: dataToSend });

            const response = await fetch(endpoint, {
                method,
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(dataToSend)
            });

            console.log('Response status:', response.status);

            if (response.ok) {
                if (activeTab === 'clients') {
                    fetchClients();
                } else {
                    fetchProjects();
                }
                setShowForm(false);
                setSelectedItem(null);
                setFormError(null);
                alert('Saved successfully!');
            } else {
                const contentType = response.headers.get('content-type');
                let errorMessage = `Error: ${response.status}`;

                if (contentType && contentType.includes('application/json')) {
                    try {
                        const errorData = await response.json();
                        errorMessage = errorData.title || errorData.message || errorMessage;
                    } catch (e) {
                        const text = await response.text();
                        errorMessage += ` - ${text || 'Unknown error'}`;
                    }
                } else {
                    const text = await response.text();
                    errorMessage += ` - ${text || 'Unknown error'}`;
                }

                setFormError(errorMessage);
                console.error('Error response:', errorMessage);
            }
        } catch (error) {
            setFormError(`Error saving item: ${error.message}`);
            console.error('Error saving item:', error);
        }
    };

    const handleInputChange = (e) => {
        const { name, value } = e.target;

        // For phone numbers, only allow digits, +, and spaces
        if (name === 'phoneNumber1' || name === 'phoneNumber2') {
            const sanitized = value.replace(/[^\d+\s]/g, '');
            setFormData(prev => ({
                ...prev,
                [name]: sanitized
            }));
        } else {
            setFormData(prev => ({
                ...prev,
                [name]: value
            }));
        }
    };

    return (
        <div className="app-container">
            <h1>Real Estate Monitoring</h1>

            <div className="tabs">
                <button 
                    className={`tab ${activeTab === 'clients' ? 'active' : ''}`}
                    onClick={() => setActiveTab('clients')}
                >
                    Clients
                </button>
                <button 
                    className={`tab ${activeTab === 'projects' ? 'active' : ''}`}
                    onClick={() => setActiveTab('projects')}
                >
                    Projects
                </button>
            </div>

            <div className="content-wrapper">
                {/* List View */}
                <div className="list-view">
                    <button className="btn-add" onClick={handleAddNew}>
                        Add New {activeTab === 'clients' ? 'Client' : 'Project'}
                    </button>

                    {loading ? (
                        <p><em>Loading...</em></p>
                    ) : activeTab === 'clients' ? (
                        <div className="items-list">
                            {clients.length === 0 ? (
                                <p>No clients found. Click "Add New Client" to create one.</p>
                            ) : (
                                clients.map(client => (
                                    <div
                                        key={client.id}
                                        className={`item ${selectedItem?.id === client.id ? 'selected' : ''}`}
                                        onClick={() => handleSelectItem(client)}
                                    >
                                        <strong>{client.firstName} {client.lastName}</strong>
                                        <p>{client.emailAddress}</p>
                                    </div>
                                ))
                            )}
                        </div>
                    ) : (
                        <div className="items-list">
                            {projects.length === 0 ? (
                                <p>No projects found. Click "Add New Project" to create one.</p>
                            ) : (
                                projects.map(project => (
                                    <div
                                        key={project.id}
                                        className={`item ${selectedItem?.id === project.id ? 'selected' : ''}`}
                                        onClick={() => handleSelectItem(project)}
                                    >
                                        <strong>{project.name}</strong>
                                        <p>{project.clientName}</p>
                                    </div>
                                ))
                            )}
                        </div>
                    )}
                </div>

                {/* Detail/Form View */}
                <div className="detail-view">
                    {showForm ? (
                        <ClientProjectForm 
                            isClient={activeTab === 'clients'}
                            formData={formData}
                            onChange={handleInputChange}
                            onSave={handleSave}
                            onCancel={() => {
                                setShowForm(false);
                                setFormError(null);
                            }}
                            clients={clients}
                            error={formError}
                        />
                    ) : selectedItem ? (
                        activeTab === 'clients' ? (
                            <ClientDetail 
                                client={selectedItem}
                                onEdit={() => handleEdit(selectedItem)}
                                onDelete={() => handleDelete(selectedItem.id)}
                            />
                        ) : (
                            <ProjectDetail 
                                project={selectedItem}
                                onEdit={() => handleEdit(selectedItem)}
                                onDelete={() => handleDelete(selectedItem.id)}
                            />
                        )
                    ) : (
                        <p className="placeholder">Select or add an item to view details</p>
                    )}
                </div>
            </div>
        </div>
    );
}

function ClientDetail({ client, onEdit, onDelete }) {
    return (
        <div className="detail">
            <h2>{client.firstName} {client.lastName}</h2>
            <div className="detail-info">
                <p><strong>Middle Name:</strong> {client.middleName}</p>
                <p><strong>Address:</strong> {client.address}</p>
                <p><strong>Phone 1:</strong> {client.phoneNumber1}</p>
                <p><strong>Phone 2:</strong> {client.phoneNumber2}</p>
                <p><strong>Email:</strong> {client.emailAddress}</p>
                <p><strong>Projects:</strong> {client.projects?.length || 0}</p>
                {client.projects && client.projects.length > 0 && (
                    <div>
                        <strong>Project List:</strong>
                        <ul>
                            {client.projects.map(p => (
                                <li key={p.id}>{p.name}</li>
                            ))}
                        </ul>
                    </div>
                )}
            </div>
            <div className="detail-actions">
                <button className="btn-edit" onClick={onEdit}>Edit</button>
                <button className="btn-delete" onClick={onDelete}>Delete</button>
            </div>
        </div>
    );
}

function ProjectDetail({ project, onEdit, onDelete }) {
    return (
        <div className="detail">
            <h2>{project.name}</h2>
            <div className="detail-info">
                <p><strong>Client:</strong> {project.clientName}</p>
                <p><strong>Start Date:</strong> {new Date(project.startDate).toLocaleDateString()}</p>
                <p><strong>Budget:</strong> {project.budget ? `$${project.budget.toLocaleString()}` : 'Not specified'}</p>
                <p><strong>Description:</strong> {project.description || 'No description'}</p>
            </div>
            <div className="detail-actions">
                <button className="btn-edit" onClick={onEdit}>Edit</button>
                <button className="btn-delete" onClick={onDelete}>Delete</button>
            </div>
        </div>
    );
}

function ClientProjectForm({ isClient, formData, onChange, onSave, onCancel, clients, error }) {
    return (
        <div className="form">
            <h3>{formData.id ? 'Edit' : 'Add New'} {isClient ? 'Client' : 'Project'}</h3>
            {error && (
                <div style={{
                    padding: '12px',
                    marginBottom: '15px',
                    backgroundColor: '#fee',
                    border: '1px solid #fcc',
                    borderRadius: '4px',
                    color: '#c33',
                    fontSize: '0.9em'
                }}>
                    <strong>Error:</strong> {error}
                </div>
            )}
            {isClient ? (
                <>
                    <input 
                        type="text" 
                        name="firstName" 
                        placeholder="First Name*" 
                        value={formData.firstName || ''}
                        onChange={onChange}
                        required
                    />
                    <input 
                        type="text" 
                        name="middleName" 
                        placeholder="Middle Name*" 
                        value={formData.middleName || ''}
                        onChange={onChange}
                        required
                    />
                    <input 
                        type="text" 
                        name="lastName" 
                        placeholder="Last Name*" 
                        value={formData.lastName || ''}
                        onChange={onChange}
                        required
                    />
                    <input 
                        type="text" 
                        name="address" 
                        placeholder="Address*" 
                        value={formData.address || ''}
                        onChange={onChange}
                        required
                    />
                    <input 
                        type="tel" 
                        name="phoneNumber1" 
                        placeholder="Phone Number 1*" 
                        value={formData.phoneNumber1 || ''}
                        onChange={onChange}
                        required
                    />
                    <p style={{ fontSize: '0.85em', color: '#999', marginTop: '5px', marginBottom: '15px' }}>
                        Exactly 11 digits starting with 0 (e.g., 01001234567) or with +20 country code (e.g., +201001234567). No other format accepted.
                    </p>
                    <input 
                        type="tel" 
                        name="phoneNumber2" 
                        placeholder="Phone Number 2 (optional)" 
                        value={formData.phoneNumber2 || ''}
                        onChange={onChange}
                    />
                    <p style={{ fontSize: '0.85em', color: '#999', marginTop: '5px', marginBottom: '15px' }}>
                        Exactly 11 digits starting with 0 (e.g., 01001234567) or with +20 country code (e.g., +201001234567). No other format accepted.
                    </p>
                    <input 
                        type="email" 
                        name="emailAddress" 
                        placeholder="Email Address*" 
                        value={formData.emailAddress || ''}
                        onChange={onChange}
                        required
                    />
                    <p style={{ fontSize: '0.85em', color: '#999', marginTop: '5px', marginBottom: '15px' }}>
                        Must end with @gmail.com (e.g., user@gmail.com)
                    </p>
                </>
            ) : (
                <>
                    <input 
                        type="text" 
                        name="name" 
                        placeholder="Project Name*" 
                        value={formData.name || ''}
                        onChange={onChange}
                        required
                    />
                    <input 
                        type="date" 
                        name="startDate" 
                        value={formData.startDate ? (typeof formData.startDate === 'string' ? formData.startDate.split('T')[0] : formData.startDate) : ''}
                        onChange={onChange}
                        required
                    />
                    <input 
                        type="number" 
                        name="budget" 
                        placeholder="Budget (optional)" 
                        value={formData.budget || ''}
                        onChange={onChange}
                        step="0.01"
                    />
                    <textarea 
                        name="description" 
                        placeholder="Description (optional)"
                        value={formData.description || ''}
                        onChange={onChange}
                    ></textarea>
                    <select 
                        name="clientId" 
                        value={formData.clientId || ''}
                        onChange={onChange}
                        required
                    >
                        <option value="">Select a Client*</option>
                        {clients.map(client => (
                            <option key={client.id} value={client.id}>
                                {client.displayName}
                            </option>
                        ))}
                    </select>
                </>
            )}
            <div className="form-actions">
                <button className="btn-save" onClick={onSave}>Save</button>
                <button className="btn-cancel" onClick={onCancel}>Cancel</button>
            </div>
        </div>
    );
}

export default App;