## Pattern

Binary search on the answer: try a time limit, check whether it is enough, and rule out every limit on one side of it.

## Key insight

A cleared metre stays cleared, so the count never drops as the limit grows. The seconds split once, into too early and enough, and one count in the middle settles a whole side.

## Questions that lead there

1. Show `question`. How long does the worker with time 3 need for one metre, for two, and for three?
2. The mountain is 5 metres and the times are 1 and 3. Who should take the first metre? And the next? Show `next-metre`, then step through it.
3. Why can no other split finish before the last cell we took?
4. How many turns does that take for a mountain of a billion metres?
5. Let's name a limit instead: 7 seconds. How many metres can each worker clear? Show `one-limit`, then step through it.
6. How would you get that number without adding up metre by metre? Show `whole-metres`, one stage at a time.
7. What does a row cost in units, and what do the first x rows cost together? Which way do you round?
8. Give the crew one more second. Can the number of cleared metres go down?
9. So what do the counts look like across all the seconds? Show `never-drops`, one stage at a time.
10. You count at one second and it is enough. Which seconds are settled? What if it is too early?
11. Name a limit that is surely enough, using one worker only.
12. Which second should you try first? Show `halve-seconds`, then step through it.
13. When mid is enough, why does high move onto mid and not below it?

## Traps

- **Treating every metre as equally quick.** Ask: "How long do three metres take a worker with time 3?" Let them run `cost-grows-trap`.
- **Giving the whole mountain to the fastest worker.** Ask what the other worker is doing in those seconds. Let them run `equal-pair-six`.
- **Splitting the metres evenly.** Ask whether a worker with time 7 should get as many metres as one with time 2. Let them run `two-workers-random`.
- **Asking for more metres than the mountain has.** Ask whether reaching the height exactly is enough. Let them run `equal-pair-six`.
- **Moving high below a mid that is enough.** Ask what happens if mid was the answer. Let them run `equal-workers`.
- **Taking the root of twice the budget as the metres.** Ask how many metres a budget of 2 units pays for. Let them run `lone-worker-six`.
- **Keeping seconds in 32 bits.** Ask how large the answer can get. Let them run `large-lone-slow-worker`.

## Prerequisites

- Integer division and square roots, both rounded down.
- The sum 1 + 2 + ... + x is x(x + 1) / 2.
- Binary search on a sorted list.
- What a heap gives you: its smallest item, quickly.
