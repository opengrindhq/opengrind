You've joined the team that runs the warehouse and order service of a small online shop. Pickers take paid orders off the shelves and ship them. The README at the project's root describes the service, who may call what, every endpoint and the demo data every start begins with.

The warehouse found three problems:

- "Sam shipped D-1007 with the tracking code left empty by mistake. The service took it, and the customer has nothing to track."
- "After Lena picked D-1008, the kettle shelf A-01 says 7 on hand and still 1 held. Nothing is waiting for a kettle."
- "D-1007 went out with the standard carrier and tracking code TRK-1007. The order says carrier TRK-1007 and tracking code standard."

The picking tests show these as failing tests. Fix them first; the clock in the tests is fixed at Monday 15 March 2027, 09:00 UTC.

Then the pickers need their queue. Add `GET /api/picking/queue` for pickers, managers and admins. It lists the paid orders, the longest-paid first. Each has `orderId`, `number`, `customerName` and `paidAt`, and `picks`: one per shelf an order line is held on, by shelf code, with `lineId`, `sku`, `name`, `locationCode` and `quantity`. Customers get 403. Add it to the README's API section too. The last tests in the picking tests cover it.

When you submit, more tests check the same rules on other orders. The project has other issues that this review doesn't cover, some of them listed in the README. Leave them alone, and keep every test that passes today passing.
