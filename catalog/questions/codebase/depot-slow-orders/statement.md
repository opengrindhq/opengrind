You've joined the team that runs the warehouse and order service of a small online shop. Pickers and managers work from its orders list, and customers see their own orders through it. The README at the project's root describes the service, its rules and every endpoint, and lists the demo data every start begins with.

Since the shop got busier, the warehouse has two complaints about the orders list:

- "The orders list gets slower the more orders a page shows. A page of fifty takes seconds, and the database is busy the whole time we have it open. A page should cost the same few queries however long it is."
- "The item count is wrong. An order of four mugs says 1 item, and an order of two notebooks and a lamp says 2."

Your ticket is to fix both. The orders-list tests show them as failing tests: one counts the database queries a request takes, and another checks the item count. The clock in the tests is fixed at Monday 15 March 2027, 09:00 UTC. When you submit, more tests check the customers' own list and pages of other sizes.

The project has other issues that this ticket doesn't cover, some of them listed in the README. Leave them alone: change only what the ticket needs, and keep every test that passes today passing.
