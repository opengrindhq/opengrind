## Pattern

Do the slow lookup work once, when the object is made. Then keep the smallest fact that later calls need: here, a count of calls.

## Key insight

A customer's number alone decides the discount, and their own lines alone decide the bill. So the object keeps the prices by product ID and one count, and forgets every bill.

## Questions that lead there

1. Show `question`. Which of these four customers get the discount? What does the first customer pay?
2. A bill line gives you a product ID. How would you find its price?
3. With 200 products and 200 lines on a bill, how many checks could that take? Does the shop's list ever change between checkouts?
4. What could the constructor prepare, so that each line reads one price? Show `price-by-id`, then step through it.
5. Customer 1's bill starts with product 80, which the shop lists last. Why does that cause no trouble?
6. Two customers bring the same basket. How can the code tell that one of them gets the discount?
7. What is the least the object must remember from one call to the next? Do any earlier bills matter?
8. With `n` equal to 3, what do customers 3 and 6 have in common that customer 4 does not? Show `every-nth`, then step through it.
9. What if the check were "has the count reached `n`"? Ask which customers that picks out, then show `keeps-going`.

## Traps

- **The discount never stops.** The rule checks that the count is at least n. Ask: "What does the customer right after the nth one pay?" Let them run `trap-discount-keeps-going`.
- **The first customer gets the discount.** The count is tested before it goes up, so customer 1 is tested with zero. Ask what zero leaves over when divided by n. Let them run `example-1`.
- **Price read by place, not by ID.** Line j of the bill is given the price at place j of the shop's list. Ask whether a bill has to follow the shop's order. Let them run `products-listed-out-of-order`.
- **Paying the discount.** The bill is multiplied by the discount itself. Ask what a customer pays at 100 percent off. Let them run `full-discount`.
- **A sum too big for a 32-bit integer.** In C++ or Java, a large bill held as an integer and then multiplied by a percent goes past the limit. Let them run `large-catalogue`.

## Prerequisites

- A class that keeps values between calls.
- A hash map from a key to a value.
- What is left over after a division, and the operator that gives it.
