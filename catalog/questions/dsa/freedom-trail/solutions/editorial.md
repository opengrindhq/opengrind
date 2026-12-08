## Try every choice of copy for each letter

Each letter of the word can be spelled from any dial position that holds it. So a full spelling is one choice of copy per letter. For each choice, add up the turns and presses, and keep the cheapest total. The turns between two positions take the shorter way round.

This is correct, but the number of choices multiplies with every letter. For a hundred-letter word where each letter has several copies, it never finishes.

## Table of best costs from the end of the word

Let `cost[p]` be the fewest steps to spell the rest of the word, when dial position `p` is under the pointer. Start with the end of the word, where nothing is left, so every cost is 0. Then go back through the word one letter at a time. For each dial position `p`, the new cost is the cheapest move to a copy `q` of the letter, plus one press, plus `cost[q]` from the row before.

Walk through `abcde` with the word `ca`. Only one `a` is on the dial, at position 0, and one `c`, at position 2. Start with the last letter, `a`. From position 0 the cost is 1, the press. From position 2 the cost is 2 turns plus a press, which is 3. Now the letter `c`. From position 0, turn to position 2 (two steps), press, then spell the rest from position 2, which costs 3. That is 2 + 1 + 3 = 6, the answer.

Each step fills one row of `r` costs, and each cost looks at the copies of one letter. The work is O(m · r²) time and O(r) space for the current row.
