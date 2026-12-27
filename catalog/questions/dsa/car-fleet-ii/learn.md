## Pattern

A monotonic stack, filled from the front of the road back. It holds the cars ahead that are still worth asking.

## Key insight

A meeting with a car counts only if it comes before that car joins another one. A car that one car can skip is useless to every car behind it too, because nobody can pass.

## Questions that lead there

1. Show `question`. If both cars keep their speed, how long until the car behind reaches the one ahead?
2. When does that sum go wrong? Show `joined-first` up to where the first car joins. What speed do the two drive at now?
3. Show where the blue car aims. Is anything there when it arrives? Then show what it really hits.
4. So what must we know about the car ahead before we trust a meeting time? Which end of the road should we start from?
5. With no cleverness, which cars would each car ask, and in what order? How many questions is that for 100,000 cars where nobody ever catches anybody?
6. Show `slower-between`. Can the slower car ever reach the one ahead of it? Can a car from behind reach that one first?
7. So when one car skips another, who else can skip it?
8. Show `walk`, then step through it. At each step ask first: does this meeting count, and if not, which of the two reasons is it?
9. Why does a car stop at the first meeting that counts, without looking deeper in the pile?
10. How many times can one car go on the pile, and how many times can it be dropped?

## Traps

- **Using only the car directly ahead, at its starting speed.** Ask: "What speed is that car doing by the time you get there?" Let them run `merged-fleet-ahead`.
- **Dropping only the cars that are not slower.** A slower car still has to be there when we arrive. Ask when it joins the next one. Let them run `chain-of-merges`.
- **Dividing when the speeds are equal.** Ask what the gap does when both cars drive at the same speed. Let them run `equal-speeds`.
- **Taking the car off the pile after using it.** It is still on the road, and a car behind may need it. Let them run `scattered-cars`.

## Prerequisites

- Time is distance divided by speed.
- A stack: add and remove at the top only.
- Counting work by how often each item is added and removed.
