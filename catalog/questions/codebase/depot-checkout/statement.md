You've joined the team that runs the warehouse and order service of a small online shop. Customers place orders through it, and each order holds its stock for half an hour while the customer pays. The README at the project's root describes the service, its stock and checkout rules and every endpoint, and lists the demo data every start begins with.

The warehouse has sent three problems from this week:

- "We sold two desk lamps to one customer while another customer's unpaid order was holding two of our three. One of them won't get a lamp."
- "An order for seven cutting boards shows all seven held on shelf B-02, which only has four. Nothing is held on C-01, which has six."
- "A customer placed an order with a line of zero mugs. It went through, and now there's an order line nobody can pick."

Your ticket is to make checkout follow the README. The checkout tests show these as failing tests; the clock in the tests is fixed at Monday 15 March 2027, 09:00 UTC. When you submit, more tests check the same rules on other cases.

The project has other issues that this ticket doesn't cover, some of them listed in the README. Leave them alone: change only what the ticket needs, and keep every test that passes today passing.
