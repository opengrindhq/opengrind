You've joined the team that runs the warehouse and order service of a small online shop. Each new order holds its stock for half an hour while the customer pays. The README at the project's root describes the service, its checkout rules and every endpoint, and lists the demo data every start begins with.

Three problems came in this week:

- "Marco's order D-1014 stopped holding at 08:30. An admin pressed 'release now' at nine and was told nothing was released. D-1014 still says reserved."
- "Marco then paid for D-1014 at nine, half an hour after its hold ran out, and the service took the payment."
- "June cancelled her paid order D-1009. It shows as cancelled, but the day's sales report shows no refund and she never got her money back."

Your ticket is to make holds, payment and cancelling follow the README. The holds tests show these as failing tests; the clock in the tests is fixed at Monday 15 March 2027, 09:00 UTC. When you submit, more tests check the same rules on other orders.

The project has other issues that this ticket doesn't cover, some of them listed in the README. Leave them alone: change only what the ticket needs, and keep every test that passes today passing.
