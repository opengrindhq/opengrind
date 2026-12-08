## Tally the plate and each word

A word completes the plate when, for every letter, it has at least as many copies as the plate does. So first we tally the plate: lower-case it, skip everything that is not a letter, and count each letter in a list of 26 slots.

Then we go through the words in order. For each word we tally its letters the same way and compare the two tallies slot by slot. If every slot of the word is at least the plate's slot, the word completes the plate.

We keep one answer. A passing word replaces it only when it is strictly shorter. That way the first word of the shortest length is the one that stays, which is what the statement asks for. We also skip a word early when it cannot beat the current answer by length.

Take the plate `Ab1 c` with the words `cab`, `bacc`, `abcd` and `ac`. The plate needs one a, one b and one c. `cab` passes and becomes the answer. `bacc` passes but is longer, so it does not replace it. `abcd` passes too, and is longer. `ac` fails, since it has no b. The answer is `cab`.

Time is O(P + W * (L + 26)), where P is the plate length, W the number of words and L the longest word. The tallies are fixed size, so the extra space is O(1).
