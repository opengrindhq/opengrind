## Pattern

Two pointers from opposite ends, each carrying its own can, with one check when they land on the same plant.

## Key insight

A refill happens only when the can in hand holds less than the next plant needs. At a shared plant, compare the water left in the two cans, and check only the fuller one.

## Questions that lead there

1. Show `question`. Who waters the first plant, and who waters the last?
2. After Ann waters a plant, what do you need to remember about her can?
3. When does she have to refill? What if the can holds exactly what the plant needs?
4. Show `walk` and step to Ann's refill. She had some water left. What happens to that water, and does it save her anything?
5. Does anything Ann does change Ben's can? So how much do you need to keep in all?
6. Keep stepping. What happens in the middle when the number of plants is even? And when it is odd?
7. Step to the last plant. Who should water it, and what would the other choice have cost?
8. What if neither can has enough for that plant? Show `both-short`, then step through it.
9. In a tie, would the count change if Ben took the plant?

## Traps

- **Giving the shared plant to Ann every time.** Let them run `meeting-to-richer-can`. Ask how much water each can has left when they meet.
- **Refilling on an exact fit.** Ask: "The can holds 5 and the plant needs 5. Is it short?" Let them run `example-2`, where Ann's can is down to exactly what plant 1 needs. For the shared plant's own check, run `single-plant-tie`.
- **Dividing the total need by the size of the can.** Let them run `alternating-needs`. Ask what the leftover water is worth at a refill.
- **Adding a full can on top of the leftover.** A refill makes the can full, never fuller. The same test catches it: `alternating-needs`.
- **Watering the shared plant twice.** Happens when the loop also runs with both on the same plant. Let them run `example-1`.
- **Leaving the shared plant out.** The loop stops before it, so it needs its own check. Let them run `both-cans-short`.

## Prerequisites

- Arrays, and reading one from either end.
- Following a rule step by step while keeping a running count.
