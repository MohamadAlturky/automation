using FileCreatorApp;

// Initialize the application state and flow manager
var context = new SessionContext();
var flowManager = new AppFlowManager(context);

// Start the application
flowManager.Start();
