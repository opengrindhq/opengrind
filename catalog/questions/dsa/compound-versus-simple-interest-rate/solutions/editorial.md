## Try every rate

We know how far apart the two kinds of interest end up. We don't know the rate that put them there.

Going the other way is easy. Given a rate, we can work out both kinds of interest with a few sums. The rate is a whole number from 1 to 100, so we can simply try them all.

The first year is the same either way: both charge the rate on the principal. The second year differs. Simple interest charges the same amount again. Compound interest charges the rate on the principal plus the first year's interest. The extra is the second year's compound interest minus the second year's simple interest.

The picture below does this for the first example. Watch the extra grow until it reaches the difference we were given.

<figure data-figure="try-rates"></figure>

A higher rate always gives a larger extra, so only one rate can match.

Here the sums have decimals, and a computer can't store most decimals exactly. So the code accepts an extra within 0.00005 of the difference. A wrong rate always misses by at least 0.0001, so it can't slip through.

There are at most 100 rates, whatever the principal is. That is O(1) time and O(1) space.

## Square root of the gap

The first approach guesses the rate and checks the extra. To go straight from the extra to the rate, look at what the extra is made of.

The second year's compound interest is charged on two things: the principal, and the first year's interest. Simple interest charges the first of those too. So the whole difference is the interest on the first year's interest.

That makes it a percentage of a percentage. Say the rate is `r` percent. The first year's interest is `r` percent of the principal. The extra is `r` percent of that.

The picture below draws the principal as a square of 100 columns and 100 rows, 10,000 equal parts. Watch the extra turn out to be a smaller square in its corner.

<figure data-figure="by-parts"></figure>

The extra is always `r × r` parts out of 10,000. So count its parts, `difference × 10000 / principal`, and take the square root.

### Why it's correct

In symbols, `difference = principal × r × r / 10000`. Every step above holds for any rate, so this is exact. A positive number has only one positive square root, so there is only one possible rate.

The gap grows with the square of the rate, not with the rate. Twice the rate gives four times the gap. Reading the gap as plain interest, `100 × difference / principal`, returns 56 for a principal of 16 and a difference of 9. The answer is 75.

### Watch the arithmetic

- **Multiply before dividing.** In the first example, `72 / 5000` in whole numbers is already 0.
- **Use a wide enough number.** `difference × 10000` can reach 10 billion, too big for a 32-bit integer. The C++ and Java code turns the difference into a `double` first.
- **Round, don't cut.** With a principal of 10000 and a difference of 49, `sqrt(49 / 10000) * 100` comes out just below 7. Cutting off the decimals returns 6. Counting the parts first avoids this, because 49 is a whole number with an exact root.

### Cost

One multiplication, one division and one square root, whatever the input. That is O(1) time and O(1) space.
