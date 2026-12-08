## Rescan for a free letter

Each neighbouring pair of words gives one fact: a letter has to come before another. Collect those facts. Then, each round, look through the letters for one that no unplaced letter has to come before. Place it, and repeat. If a round finds no free letter, the facts loop, and the answer is empty.

This is correct. But every round searches all the facts again, and the number of rounds is the number of letters. The total work is O(k * (L + k^2)), where `L` is the total number of letters in the words.

## Queue of free letters

Build the same facts, but as a table of which letter comes before which, with a count of how many letters must come before each one. Start a stack with every letter whose count is zero. Pop a letter, add it to the answer, and for each letter it must come before, lower that count by one. A letter whose count drops to zero joins the stack.

If every letter gets placed, the placed order is valid. If some letter never reaches zero, the facts loop, and no order works.

Two cases need care. A pair must be counted once, even when it appears in several neighbouring words. And when one word is the start of the word before it, no letter order can help, so the answer is empty.

On the first example, `words = ["cab", "cca", "bca"]` with `k = 4`, the first pair gives a before c, and the second gives c before b. The counts are a `0`, b `1`, c `1`, d `0`. The stack starts with a and d. Pop d, then a: c drops to `0`. Pop c: b drops to `0`. Pop b. The answer is `dacb`.

This takes O(L + k^2) time, and O(k^2) space for the table.
