## Pattern

Greedy scan: walk the list once and take a word each time its group changes.

## Key insight

Neighbouring words with equal groups form a run. A pick can hold at most one word from each run, and taking the first word of every run reaches that limit.

## Questions that lead there

1. Show `question`. Which words could you keep here, and which two can't both stay?
2. Say a pick ends at one particular word. Which earlier words could come just before it?
3. How would you use that to find the longest pick ending at each word? Show `ending-here`, then step through it.
4. How much looking back is that for `n` words?
5. Show `cut-into-runs` with only the words. Where does the group change along the list?
6. Show the runs. Take two words from the same run. What lies between them, and can any of it separate them?
7. So how long can a pick be at most, and how could you reach that? Now show one word from each run.
8. How can you tell, at one word, that a new run starts? Show `take-changes`, then step through it.
9. Would the answer still be right if you took the last word of each run?

## Traps

- **Comparing with the first word's group.** Ask: "Which word will sit next to this one in your pick?" Let them run `two-ones`, where this takes two words from group 1 in a row.
- **Leaving out the first word.** A loop that starts at the second word never adds the first. Let them run `single-word`, where the pick comes back empty.
- **Waiting for a 0 to start.** The pick may start with either group. Let them run `switch-back`, where the first word is in group 1 and skipping it costs a word.
- **Returning a count or positions.** Ask what the question wants back: the words themselves, in order.

## Prerequisites

- Arrays and a single pass over them.
- What a subsequence is: some items of a list, kept in their original order.
