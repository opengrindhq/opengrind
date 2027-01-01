## Pattern

Counting groups with a formula, when the groups that break the rule are easier to count than the ones that fit. Count everything, then take away what breaks the rule. This is called complementary counting.

## Key insight

Every trio is all men, all women or mixed, and never two of these. So all trios, minus the all-men ones, minus the all-women ones, leaves exactly the mixed ones.

## Questions that lead there

1. Show `question`. Why does the last choice not count?
2. If you listed trios by hand, how would you avoid writing the same three people twice?
3. Show `every-trio`, then step through it. Before each step, ask whether the trio has both a man and a woman.
4. Roughly how does the number of trios grow when the number of people doubles?
5. Show `six-orders` up to the people. How many ways are there to pick three of them, one after another?
6. Show the next part. How many of those picks give the same three people? What should we divide by?
7. Now go back to the rule. In what ways can a trio break it?
8. How many trios are all men? Which numbers go in the formula?
9. Show `take-away`, then step through it. Before the last step, ask what is left and why.
10. Can one trio be taken away twice?

## Traps

- **Taking away only the all-men trios.** Ask: "Can a committee be made only of women?" Let them run `only-women`, where it gives 10, not 0.
- **One man, one woman, then anyone.** Ask: "With 2 men and 1 woman, which man did you pick first?" Let them run `two-men-one-woman`, where it gives 2, not 1.
- **Counting picks in order.** Ask whether picking the same people in another order makes a new committee. Let them run `example-1`, where leaving out the division gives 54, not 9.
- **32-bit integers.** Ask how large the product is before the division. Let them run `full-pair` in C++ or Java, where the answer is about a thousand trillion.

## Prerequisites

- Nested loops.
- Multiplying the number of choices at each pick.
- 32-bit and 64-bit integers.
