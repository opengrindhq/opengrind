You've joined the team behind a small outpatient clinic's booking and billing service. After a visit, the doctor or the front desk makes an invoice for it: lines of work done, an optional discount, and the share the patient's insurer pays. The README at the project's root describes the billing rules, every endpoint and the demo data every start begins with.

The clinic's bookkeeper has sent three notes:

- "A 15% discount on a 45.50 visit came to 6.82. My calculator says 6.825, which is 6.83."
- "Ana Silva's insurer covers 80%. On a 200.00 bill with 10% off, the insurer was billed 160.00 and Ana only 20.00. The insurer should pay its share of what's left after the discount."
- "Someone saved an invoice with a line of quantity 0, and another with a price of minus 20. The API should have refused both."

Your ticket is to make invoices follow the README's billing rules. The invoice tests show the notes as failing tests. When you submit, more tests check the same rules on other amounts and other invalid lines.

The project has other rough edges that this ticket doesn't cover, some of them listed in the README. Leave them alone: change only what the ticket needs, and keep every test that passes today passing.
