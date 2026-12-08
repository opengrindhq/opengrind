A shop runs a referral scheme. Each row of `shoppers` is one shopper, and two shoppers can have the same `nickname`. `referred_by` holds the `shopper_id` of the shopper who referred them, or NULL when they joined without a referral. Nothing guarantees that a `referred_by` value matches a row of `shoppers`.

Return the nickname of every shopper who was **not** referred by shopper 3. Shoppers who were referred by nobody belong in the result.

## Output

One column, `nickname`, with one row for each matching shopper. The rows can come in any order.
