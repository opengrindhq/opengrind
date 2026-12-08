A bakery keeps one row for each baker in `bakers`. Each baker has a `baker_id`, which is unique, a `baker_name`, and `annual_pay`, the yearly pay in pounds, which is never NULL. `lead_baker_id` holds the `baker_id` of the lead baker who supervises this baker. It is NULL for a baker with no lead at all, such as the head baker. A lead can leave the bakery and lose their row, so `lead_baker_id` may hold an id that is not a row of `bakers`.

Return the `baker_id` and `baker_name` of every baker whose `annual_pay` is under 30000, whose `lead_baker_id` is not NULL, and whose lead is no longer a row of `bakers`. A baker paid exactly 30000 is not included. A baker whose lead is still a row of `bakers` is not included. A baker with no lead at all is not included.

## Output

Two columns, `baker_id` and `baker_name`, with one row for each matching baker, in ascending order of `baker_id`. Each baker appears once.
