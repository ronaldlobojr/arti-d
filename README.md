# codingtestv3. Created in Net 8.0 // Visual Studio 2022

Coding Test Background

An existing and unused API has been discovered by the architect.  
As part of a new project, you have been selected to complete this API and use it to work on the user stories identified.
You have the freedom to do it anyway you want and demonstrate your strengths. 

Few suggestions are
- Build one or more libraries or services
- Build one or more APIs / services
- Optionally build a single page app or a web front end
- Optionally deploy your application with build pipelines

Like true agile teams, we prioritise and build our features in small iterations. 
You are expected to commit your in changes in git and not submit your code any other way.

The user stories build up to provide a richer experience with each adding some enhancements.
We care a lot about clean design, clean code, good tests and continuous delivery practices. 

Demonstrate your strengths in these aspects.


# ===================================================================================
# USER STORY START
# ===================================================================================

Background:
There is substantial delay in loading the GetOrders endpoint slowing down work of the customer agents.

# ===================================================================================

User Story 1:
As a customer agent, I would like to be able to fetch the Orders quickly.

Acceptance Criteria:
	1. Fix the GetOrders endpoint so it will load quickly. 
	   The method is up to the developer's discretion.
	2. Fix the GetById endpoint so it will load quickly. 
	   The method is up to the developer's discretion.
	
# ===================================================================================

User Story 2:
As a customer agent, I should be able to delete any order in the list

Acceptance Criteria:
	1.  Create a new DeleteById endpoint in order to allow the user to delete orders.

# ===================================================================================

User Story 3:
As a customer agent, I would like all my changes to persist even if the application restarts

Acceptance Criteria:
	1. Using the CSVs, the data should be converted to a local database.


# ===================================================================================
# BELOW ARE OPTIONAL USER STORIES
# ===================================================================================

User Story 4:
As a customer agent, I should be able to visualise the table a UI

Acceptance Criteria:
	1.  Create an interface for the data using a framework. e.g. angular
	2.  When an order detail is viewed, it should show all product purchases inside 
	    the order and the TOTAL purchase price

# ===================================================================================

User Story 5:
As a customer agent, I should be able to update the selected order.

Acceptance Criteria:
	1.  Customer Agents should be able to update the following order details.
		- First Name
		- Last Name
	2.  The entry date should be updated and saved permanently.

# ===================================================================================

User Story 6:
As a customer agent, only allowed users should be able to access these endpoints

Acceptance Criteria:
	1.  The endpoints should be restricted to specific ip addresses 
	that are defined in the application or externally 
	(e.g. Azure KeyVault / App Configuration)

# ===================================================================================

User Story 7:
As a software developer, this application should be able to be deployed anywhere easily

Acceptance Criteria:
	1.  This application should have a Dockerfile which can be tested locally.

# ===================================================================================

