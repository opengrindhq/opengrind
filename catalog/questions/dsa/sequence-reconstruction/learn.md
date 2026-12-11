## Pattern

Ordering values from "this comes before that" rules, then asking whether the order is forced. It is a topological sort that also checks for uniqueness.

## Key insight

Each pair of neighbours inside a list is an arrow. Rebuild the order by taking a value with no arrows left pointing at it. If two values are free at the same step, either could go first, so two shortest orders exist. The order is the only one when exactly one value is free at every step and every value of nums shows up in some list. Equivalently, every neighbouring pair of nums must be stated as neighbours in some list.

## Questions that lead there

1. In the second example, what other order of the three values keeps both lists?
2. What exactly does one list tell you about the order? Which of its facts are enough to give the rest?
3. If you had to rebuild an order from the lists alone, which value could you place first?
4. After placing it, which values become allowed next?
5. What does it mean when two values are allowed at the same step?
6. What happens to the answer when some value of nums is in no list at all?

## Traps

- **Checking only that the lists fit nums.** They check every list keeps the order of nums and every value shows up, then return true. Ask: "If every list holds one value, which orders do they rule out?" Run `singles-only-trap`.
- **Checking the start only.** They count values with nothing before them once, at the start. Ask: "After you place the first value, how many could come next?" Run `long-range-trap`.
- **Values named alone.** They build the graph from the pairs, so a value in a one-value list never enters it. Ask: "Where does a list with a single value show up in your graph?" Run `one-value`.
- **A value in no list.** They rebuild the order from the values the lists mention and never compare that count with n. Ask: "Is nums still the shortest if some value is never mentioned?" Run `missing-value`.

## Prerequisites

- Directed graphs stored as adjacency lists.
- A topological sort with a queue of values that have no incoming arrows.
- What a subsequence is.
