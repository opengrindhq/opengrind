## Pattern

Rebuilding an order from "this comes before that" rules, and asking at every place whether there was a choice. It is a topological sort that also checks the order is the only one.

## Key insight

Two neighbours inside a list give an arrow from the first to the second. Only a free value, one with no arrow left into it, can come next. If exactly one value is free at every step, and every value of `nums` is in some list, the order is forced. If two are free together, either can go first, so there are two shortest sequences.

## Questions that lead there

1. Show `question`. What does each list tell you about the order of its values?
2. If some value of `nums` were in no list, would `nums` still be the shortest?
3. Now forget `nums`. Which value could come first, going by the lists alone?
4. After you place it, which values may come next? Show `rounds`, then step through it.
5. How much of each round's looking was wasted? How many looks is that for 10,000 values?
6. We do have `nums`. Could two of its neighbours swap? What in the lists would stop them? Show `neighbours`, then step through it.
7. What if no list has both of them? Show `swap`.
8. Now suppose `nums` isn't given. When exactly does a value become free? Show `take`, then step through it.
9. What does it mean when two values are free at the same time? Show `fork`.

## Traps

- **Checking only that the lists fit nums.** They check that every list keeps the order of nums and that every value shows up, then return true. Ask: "If every list holds one value, which orders do they rule out?" Let them run `singles-only-trap`.
- **Checking the start only.** They count the free values once, at the start. Ask: "After you place the first value, how many could come next?" Let them run `long-range-trap`.
- **Values that stand alone.** They build the graph from pairs only, so a value in a one-value list never enters it. Ask: "Where does a list with a single value show up in your graph?" Let them run `one-value`.
- **A value in no list.** They rebuild the order from the values the lists hold and never compare that count with n. Ask: "Is nums still the shortest if some value is in no list?" Let them run `missing-value`.

## Prerequisites

- A directed graph stored as a list of neighbours for each value.
- A queue.
- What a subsequence is.
