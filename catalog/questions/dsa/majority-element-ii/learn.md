## Pattern

Count values against a threshold, and limit how many candidates you need to count.

## Key insight

Fewer than three values can each fill more than a third of a list. So a single pass that keeps two candidates is enough to find every possible answer. A second count then checks the candidates.

## Questions that lead there

1. How many copies of one value does it take to pass a third of a list of 9?
2. Could three different values each pass a third? What would their total need to be?
3. When a new value meets two different candidates, what can safely be cancelled?
4. Why is one more count needed after the scan?
5. Does the rule for more than half find more values or fewer than the rule for a third?

## Traps

- **Half the list.** Ask what fraction each answer needs to pass. Let them run `third-not-half`.
- **Skipping the final count.** Ask: "Is a candidate left at the end always an answer?" Let them run `no-answer`.
- **One candidate only.** Ask whether two different values could both pass. Let them run `two-heavy`.

## Prerequisites

- Counting occurrences of values.
- Why a total can only hold so many large parts.
