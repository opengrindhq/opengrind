A cafe keeps three tables. `patrons` has one row for each patron, with `patron_name`. `cafe_items` is the catalogue: one row for each item the cafe sells, with `item_code` and `item_title`. `cafe_purchases` has one row for each purchase, with the `patron_id` of the buyer, the `item_code` bought, and the day `bought_on` as text such as '2026-02-01'. No column is ever NULL.

Some purchases name an `item_code` that is not in the catalogue, for example an item the cafe no longer sells. Such a purchase does not count toward the catalogue at all. A patron who bought the same item several times has bought that item once, for this purpose.

Return the `patron_name` of every patron who has bought every item in the catalogue at least once. A patron who has bought only some of the catalogue is left out, and so is a patron who has bought nothing. If the catalogue is empty, nothing is returned. If nobody qualifies, the answer is empty. Each qualifying patron appears once.

## Output

One column, `patron_name`, with one row for each qualifying patron. The rows can come in any order.
