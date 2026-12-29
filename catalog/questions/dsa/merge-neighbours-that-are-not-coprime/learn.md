## Pattern

A stack of finished values, where no two neighbours share a factor. Each new number merges with the top until the two are coprime.

## Key insight

A new number can only touch the last finished value. A merge makes a new number and uncovers the value before it, so check again until the two share nothing.

## Questions that lead there

1. Show `question`. Which neighbours share a factor above 1, and what does each such pair become?
2. How would you do it by hand, from the left? Show `step-back` and step to the first merge.
3. The new number is 30. Why look back at the number before it?
4. Neither 9 nor 6 shares a factor with 25. Why does 25 merge in the end?
5. Look at the numbers on the right. What happens to them at every merge? What does that cost for 100,000 copies of 2?
6. Suppose the numbers on the right were not in the list yet. Which finished value could a new number touch?
7. Show `finished-values` and step until 6 arrives. It merges with 10. What must be checked next?
8. Step until 450 is compared with 7. Why does the merging stop, and why is nothing under 7 checked?
9. At the last step, 4 and 450 share a factor. Why don't they merge?
10. Where did every change happen? What do we call a list used that way?
11. How many merges can the whole run have, if each leaves one number fewer?

## Traps

- **Merging only once.** Ask: "You made a new number. What is it next to now?" Let them run `back-merge`. The picture never-look-back shows the same run.
- **Merging with the original number instead of the merged one.** Ask what is in hand after the first merge. Let them run `example-4`.
- **Multiplying the two numbers and leaving it there.** Ask for the smallest number that both 4 and 6 divide. Let them run `example-1`.
- **Merging any two equal numbers.** Ask for the largest factor that 1 and 1 share. Let them run `all-ones`.
- **Multiplying before dividing, in C++ or Java.** Ask how big the product can get before the division. Let them run `top-value`.

## Prerequisites

- Greatest common divisor, and finding the least common multiple from it.
- Lists: adding, removing and reading at the end.
- A loop inside a loop, with a condition that stops the inner one.
