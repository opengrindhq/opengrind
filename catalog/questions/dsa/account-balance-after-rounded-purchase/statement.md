You start with a bank balance of 100 dollars. A purchase costs `purchase_amount` dollars.

Before the purchase is paid, its price is rounded to the nearest multiple of 10. Zero counts as a multiple of 10. A price that sits exactly halfway between two multiples of 10 rounds up, so 5 becomes 10 and 25 becomes 30.

The rounded price, not the original one, is taken from the balance. Return the balance left afterwards.

<figure data-figure="question"></figure>

## Constraints

- `0 <= purchase_amount <= 100`
- `purchase_amount` is a whole number of dollars.
