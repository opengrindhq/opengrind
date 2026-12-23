The table `shoppers` has one row for each shopper in a shop's referral scheme. `shopper_id` is different on every row, but two shoppers can have the same `nickname`.

`referred_by` holds the `shopper_id` of the shopper who referred them, or `NULL` when nobody did. The referrer, shopper 3 included, may have no row in `shoppers`.

Return the nickname of every shopper who was **not** referred by shopper 3. A shopper referred by nobody belongs in the result.

## Output

One column, `nickname`, with one row for each matching shopper, so a nickname can appear more than once. The rows can come in any order.
