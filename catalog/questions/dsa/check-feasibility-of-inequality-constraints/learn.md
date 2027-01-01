## Pattern

Difference constraints: turn each inequality into an arrow with a cost, then use Bellman-Ford passes to find out whether a loop has a negative total.

## Key insight

Inequalities clash only round a loop that says something is below itself. Charge a little for each strict sign, and every such loop has a total below zero. Then repeated passes either settle on values that fit, or never settle.

## Questions that lead there

1. Show `question`. Do the values 2, 3 and 4 make every inequality true?
2. Take `a < b`, `b < 3` and `a > 3`. Each looks fine alone. Why can't all three hold?
3. How could `b < 3` be written as a comparison between two boxes, if one box is the number zero? Show `round-a-loop`, then step through it.
4. What did the chain say about `b` when it came back? When would coming back be harmless?
5. How many chains could there be with 26 letters and 100,000 inequalities?
6. A loop is bad below 0, or at exactly 0 with a strict sign. How could one number per arrow cover both? Show `costs`, then step through it.
7. Why charge 1 against 30, and not 1 against 1?
8. Give every box a total of 0. What may one arrow do to the total at its end? Show `settle`, then step through it.
9. Why was `a` lowered twice?
10. A whole pass changed nothing. What do the totals give you?
11. Could the totals ever settle if a loop's costs add up to less than 0? So when can you stop and say `false`?

## Traps

- **Ignoring inequalities between two letters.** Ask: "Does a limit on b say anything about a?" Let them run `chain-bounds-trap`.
- **Treating `<` as `<=`.** Ask what the loop says when all its gaps are 0. Let them run `example-2`.
- **Calling every loop a clash.** Ask which values fit a loop made only of `<=` signs. Let them run `loop-of-three-equal`.
- **Treating `n > 7` as `n >= 8`.** Values are real numbers. Let them run `fraction-gap`.
- **Starting from the zero box only.** Ask: "Can zero reach a loop made of letters alone?" Let them run `loop-of-five-strict`.
- **Stopping after one pass.** Ask whether a total that fell late has been passed on. Let them run `example-1`.

## Prerequisites

- A graph as a list of one-way edges, each with a cost.
- Moving a term from one side of an inequality to the other.
- Keeping a best value for each item, and lowering it when a better one turns up.
