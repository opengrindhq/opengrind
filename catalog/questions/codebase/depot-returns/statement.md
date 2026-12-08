You've joined the team that runs the warehouse and order service of a small online shop. Customers ask to send goods back through it, and managers receive the parcels, restock what can be sold again and refund the customer. The README at the project's root describes the service, its returns and refund rules, who may call what, every endpoint and the demo data every start begins with.

The finance team reviewed last month's returns and found four problems:

- A picker received a return and the customer was refunded before any manager saw the parcel. Only managers and admins receive returns.
- The returns list ignores its filter: asking for the refunded returns lists every return.
- Aisha Bello sent back two mugs she bought at 10.00 each and was refunded 24.00. The mug's price went up to 12.00 after she bought them.
- Tom Weber had one of his two bottles on its way back, then asked to return both. The service took the second request, so three bottles were on their way back from an order of two.

The returns tests show these as failing tests. Fix them first; the clock in the tests is fixed at Monday 15 March 2027, 09:00 UTC. Customers still ask for returns and read their own, and every test signs in the usual way.

Then the managers need to turn a return down when the parcel doesn't match it. Add `POST /api/returns/{id}/reject` for managers and admins, with a body such as `{"note": "No fault found"}`. The note is required and not blank. It answers 200 with the return, as `GET /api/returns/{id}` shows it, with the status `REJECTED` and the note; 400 without a note; 404 with the usual error body for an unknown return; and 409 for a return that isn't `REQUESTED`. A rejected return's units may be returned again. Add it to the README's API section too. The last tests in the returns tests cover it.

When you submit, more tests check the same rules on other returns and other roles. The project has other issues that this review doesn't cover, some of them listed in the README. Leave them alone, and keep every test that passes today passing.
