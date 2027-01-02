## Pattern

Binary search on the answer, with a rolling hash to compare runs without copying them.

## Key insight

If a run of some length is on every route, so is every shorter piece of it. So one test at a middle length settles a whole side. A test is fast when each run has a number that comes from two saved ones.

## Questions that lead there

1. Show `question`. Name one city that is on every route. Is there a run of two?
2. What is the longest the answer could ever be? Which route decides that?
3. How would you check one length with no cleverness at all? Show `every-length`, then step through it.
4. What makes this slow when the routes are long? Count the lengths tested, and the cities copied for each.
5. A run of 3 is on every route. What can you say about length 2? And if no run of 5 is shared, what about 6?
6. So which length would you test first? Show `halving`, then step through it.
7. We test few lengths now. What is still slow inside one test?
8. Could each run be one number? In 1234, how do you get 234 from numbers you have already passed?
9. Do the same with cities. Show `run-number`, then step through it. Why do both routes give 1, 2 the same number?
10. These numbers get huge on a long route. What happens if we keep only a remainder?

## Traps

- **Leaving out a route.** Every route must take part in every test. Ask which routes the loop reads. Let them run `trap-last-route`.
- **Ignoring the order.** Two runs with the same cities in another order are different runs. Let them run `same-cities-shifted`.
- **Rounding the middle down.** With two lengths left, the middle is the lower one. If it works, the loop never ends. Let them run `two-same-single`.
- **One modulus only.** On long routes, different runs get the same number. Ask how many pairs of runs there are. Let them run `large-two-routes`.

## Prerequisites

- Sets, and keeping only the items two sets share.
- Binary search on a sorted list.
- Remainders after division.
