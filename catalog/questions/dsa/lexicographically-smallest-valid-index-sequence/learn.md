## Pattern

A greedy scan from the left, guided by an array worked out from the right: the latest index where each ending of `word2` can start.

## Key insight

A wrong letter at index `i` may be changed only if the letters after it still match exactly to the right of `i`. That holds when the latest index where they can start is greater than `i`.

## Questions that lead there

1. Show `question`. Which indices would you pick first? Is there a smaller list if one letter may differ?
2. Suppose I tell you which letter may be changed. How do you find the smallest list?
3. Nobody tells you which letter. What could you try? Show `each-change`, then step through it.
4. Why does the first row fail? When did that try find out?
5. How much work is that when both strings have hundreds of thousands of letters?
6. You are at an index with the wrong letter. What must be true of the letters after it before you may change this one?
7. Would it help to know the latest index where those letters can start? How would you find it for the last letter, then for the one before?
8. Show `latest`, then step through it. What does the top row tell you?
9. Now scan from the left. Show `scan`, then step through it. Why is index 0 passed over, but index 2 taken?
10. If a letter matches, could it ever be better to wait for a later one?

## Traps

- **Changing the first letter that differs.** Ask: "What is left for the next letter to match?" Let them run `trap-late-change`.
- **Looking at the wrong row.** The check is about the letters after the changed one, so it reads `latest[placed + 1]`. With `latest[placed]`, `example-3` returns an empty list.
- **Letting the rest start on the same index.** The rest must start after the changed index, not at it. With `>=`, `trap-first-change` returns an empty list.
- **Preferring an exact match.** A list with one changed letter can be smaller. Let them run `example-2` or `wide-gaps`.

## Prerequisites

- Checking whether one string can be read inside another, in order, with one scan.
- Comparing two lists by the first place they differ.
