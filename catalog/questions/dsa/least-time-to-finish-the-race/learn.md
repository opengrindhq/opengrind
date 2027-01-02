## Pattern

Dynamic programming over laps: the best time for each number of laps, built from the last run on one tire and the best time for the laps before it.

## Key insight

The laps before the last run should take their best time, and that time is the same however the race ends. So work it out once for each number of laps. A lap after a run's first that costs more than a switch plus the cheapest first lap never belongs in a best plan, so runs stay short.

## Questions that lead there

1. Show `question`. On the first tire, what do the first, second and third laps in a row take? What would a fresh tire cost instead of the second?
2. Call the laps between two switches a run. For a run of two laps, which tire would you pick? Does the position in the race matter?
3. How long should the last run be? If you can't tell, what can you try?
4. Show `splits` and step through it. What does each step add up? Which number of laps is worked out twice?
5. When is a lap on an old tire never worth running? What could you do instead at that moment, and what would it cost?
6. Show `prices` and step through it. What is the limit here? Why can the run stop at the first lap over it?
7. Does the best time for the first two laps depend on what comes after them? What could we keep, then?
8. Show `boxes` and step through it. Which box does each step read, and why is it already final? When is no switch paid?
9. How many laps can a run have at most, if lap times at least double and the limit is at most 200,000?

## Traps

- **Paying a switch before the first run.** The first tire is free. Let them run `one-lap-one-tire`.
- **Switching after every lap.** Staying on can be cheaper than a switch. Let them run `example-3`.
- **Staying on until a lap costs more than a switch and a fresh tire.** That limit says which laps are never worth it, not when to switch. Let them run `single-tire-short-switch`.
- **Guessing a fixed longest run, such as ten laps.** The limit depends on the switch time. Let them run `long-stint`.
- **Pricing only the tire with the fastest first lap.** Ask about two laps on tires `[2, 100]` and `[3, 2]`.

## Prerequisites

- Recursion, and keeping answers to smaller questions.
- Filling a list from left to right using earlier entries.
- Repeated multiplication: why lap times grow so fast.
