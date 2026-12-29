## Pattern

Group by key with a hash map: one running total for each value, then sort the values for the output.

## Key insight

The value itself says which total a weight belongs to. Store each total under its value, and no search is needed.

## Questions that lead there

1. Show `question`. Which value is in both lists, and what should its weight be in the answer?
2. Take one item from the second list. How would you find out whether its value has come before, with no cleverness? Show `search`, then step through it.
3. In the grid, which items cost the most reading? What happens to that cost as the merged list grows?
4. What do we know about an item that could take us straight to its entry?
5. What should we start from when a value has no total yet? Show `add-up`, then step through it.
6. After the last item, are the totals in the order the answer needs? Show `in-order`, then step through it.
7. What goes wrong if we store the new weight instead of adding it? Show `replaced`, then step through it.
8. Which part of the work takes the most time now: the adding or the sorting?

## Traps

- **Replacing instead of adding.** Ask: "The value already has a weight. Where does that weight go?" Let them run `shared-value-both-lists`.
- **Returning the values in the order they came.** Ask what order the answer needs. Let them run `unsorted-disjoint`.
- **Starting from the first list only.** Code that looks for a partner for each item of the first list never returns a value found only in the second. Let them run `distinct-singles`.
- **Walking both lists side by side without sorting them.** That only works when both lists are in order of value. Let them run `shuffled-small`.
- **Sorting numbers as text.** In JavaScript, a sort with no compare function puts 12 before 3. Let them run `typical-mix`.

## Prerequisites

- Reading a list of pairs in a loop.
- A hash map: storing a number under a key and looking it up.
- Sorting a list of numbers.
