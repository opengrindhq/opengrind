## Pattern

Find the best empty spot in a row when every spot's score depends only on the nearest filled spot on either side.

## Key insight

Only the positions of the people matter. Each run of empty seats between two people has a best seat exactly halfway between them. The runs at the two ends of the row have only one person nearby, so their best seat is at the far wall. The answer is the largest of those few values.

## Questions that lead there

1. For one empty seat, which people decide its score?
2. For a run of empty seats between two people, where is the best seat?
3. How far is the best seat from each person in that run?
4. What about empty seats before the first person, or after the last one?
5. Do you need to look at every seat, or only at the people?

## Traps

- **Ignoring the ends of the row.** Ask: "What is the score of the first seat in `0 0 0 1`?" Let them run `ends-trap`.
- **Counting the empty seats instead of the distance.** Ask how far the middle seat of `1 0 0 0 1` is from each person. Let them run `middle-even-gap`.
- **Trying only the middle gaps.** Let them run `scattered`, where the best seat is in a gap they might skip.
- **Repeated people.** A row with many people next to each other still has the same rule. Let them run `dense-duplicates`.

## Prerequisites

- Scanning an array once and remembering the last value seen.
- Integer division, and what it means to round down.
- Thinking about a run of values between two markers.
