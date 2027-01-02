## One exact sum, rounded once

The sum itself is short. The hard part is the last step: a total that is exactly halfway must round up, every time. So we need to know the total exactly.

### Use decimals and a round function

The direct way is to work out each part as a decimal, add them all, and call the language's `round`. It is a handful of steps, the same for any input, so it is fast.

It can still be wrong, for two reasons. Most decimals, such as 0.11, can't be stored exactly, so a tie can come out slightly too low. And some `round` functions don't send every tie up.

### Count in hundredths

The fractions come only from the percentages. One percent of a unit is one hundredth of it. So 11% of 150 is 11 × 150 = 1650 hundredths, which is a whole number. The same holds for any percentage of any whole basic amount.

Add the percentages first: 100 + 20 + 50 − 11 = 159. The picture below does this for a basic amount of 150. Watch the column where no fraction appears.

<figure data-figure="parts"></figure>

The grade allowance is in whole units, so multiply it by 100 and add it. Now the whole total is exact, in hundredths.

### Round on what is left over

To get back to whole units, divide by 100 and keep the whole part. That always rounds down, whatever is left over. We want a leftover of 50 or more to round up, so add 50 before dividing.

<figure data-figure="leftovers"></figure>

Here is the code on the test `tie-rounds-up`, with a basic amount of 150 and grade A. The exact total is 1938.5. Watch the leftover.

<figure data-figure="one-sum"></figure>

### Why it is correct

The number of hundredths is exact, because it is made only by adding, subtracting and multiplying whole numbers. A leftover of 0 to 49 stays below 100 after the 50 is added, so the total rounds down. A leftover of 50 to 99 passes into the next unit, so it rounds up. Those are all the leftovers there are.

Round only this final total. Rounding each part first can change the answer. On the test `half-basic-b`, 11% of 50 is 5.5. Rounding that to 6 first gives a total of 1579 in place of 1580.

The grade needs one check for each capital letter. Everything else, a small `a` or a digit, takes 1300.

### The trap

Python's `round` sends a tie to the even number. Even with an exact sum, that rule is wrong here. The picture shows it on the same test.

<figure data-figure="half-even"></figure>

This slip hides well. All three examples are whole numbers, and a tie at 1579.5 still goes up, because 1580 is even. So test a tie with an even number below it.

### Cost

Two multiplications, two additions and one division: O(1) time and O(1) space. The decimal version costs the same. What we gain is a total that is always right.
