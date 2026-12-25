## Pattern

Binary search on the answer: try a time, check whether it is enough, and rule out every time on one side of it.

## Key insight

A finished car stays finished, so the count never drops as time grows. The minutes split once, into too early and enough, and one count in the middle settles a whole side.

## Questions that lead there

1. Show `question`. How long does the rank 3 mechanic need for one car, and for two? What about the rank 1 mechanic?
2. Stop the clock at minute 8. How many cars can each mechanic have finished? Show `one-minute`, then step through it.
3. How do you get that number from the minute and the rank, without counting up? Which way do you round?
4. With no cleverness at all, how would you find the least minute with enough cars? Show `each-minute`, then step through it.
5. How many minutes could that try, with one rank 100 mechanic and a million cars?
6. Could you hand out the cars one by one instead? Who should get the next car? Show `next-car`, then step through it.
7. How many turns does that take for a million cars? Go back to naming a minute.
8. Let the clock run one more minute. Can the count of finished cars go down?
9. So what do the counts look like across all the minutes? Show `never-drops`, one stage at a time.
10. You count at one minute and it is enough. Which minutes are settled? What if it is too early?
11. Name a minute that is surely enough, using one mechanic only.
12. Which minute should you try first? Show `halve-minutes`, then step through it.
13. When mid is enough, why does high move onto mid and not below it?
14. A hundred thousand mechanics share only 100 ranks. How does that make each check cheaper?

## Traps

- **Giving every car to the fastest mechanic.** Ask: "What is the other mechanic doing in those minutes?" Let them run `split-beats-best`.
- **Splitting the cars evenly.** Ask: "Should a rank 100 mechanic get as many cars as a rank 1 mechanic?" Let them run `split-with-slow-mechanic`.
- **Leaving out the square root.** Ask how long two cars take, against one. Let them run `single-mechanic`.
- **Asking for more cars than there are.** Ask whether reaching the number exactly is enough. Let them run `tie-pair`.
- **Moving high below a mid that is enough.** Ask what happens if mid was the answer. Let them run `wide-gaps`.
- **Keeping minutes in 32 bits.** Ask how large the answer can get. Let them run `lone-mechanic-max`.

## Prerequisites

- Integer division and square roots, both rounded down.
- Binary search on a sorted list.
- What a heap gives you: its smallest item, quickly.
