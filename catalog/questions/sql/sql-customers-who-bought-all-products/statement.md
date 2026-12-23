A cafe wants to know which patrons have tried everything it sells.

Each row of `patrons` is one patron, with a `patron_name`. Two patrons can have the same name. Each row of `cafe_items` is one item the cafe sells now, with its `item_code` and `item_title`. These items are the catalogue.

Each row of `cafe_purchases` is one purchase: the `patron_id` of the buyer, the `item_code` bought, and the day `bought_on` as text such as '2026-02-01'. No column is ever NULL.

Return the name of every patron who has bought every item in the catalogue at least once.

- Buying the same item again changes nothing.
- An `item_code` that is not in the catalogue does not count, for or against the patron.
- A patron with no purchases is left out.
- If the catalogue is empty, return no rows.

## Output

One column, `patron_name`, with one row for each patron who qualifies. Two such patrons with the same name give two rows. The rows can come in any order.
