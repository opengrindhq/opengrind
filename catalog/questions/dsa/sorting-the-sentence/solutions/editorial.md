## Sort by the digit

Split the sentence into words. Each word ends with its position, so sort the words by their last character. Then cut that character off each word and join the rest with single spaces.

Sorting `n` words takes O(n log n) time, with O(n) space for the list of words.

Walk through `Dogs4 cats1 bird3 fish2`. The split gives `Dogs4`, `cats1`, `bird3` and `fish2`. Sorted by their last character they become `cats1`, `fish2`, `bird3` and `Dogs4`. Cut off the digits and join: `cats fish bird Dogs`.

## Drop each word into its slot

The digits run from 1 to `n` and each one appears exactly once. So the sentence has exactly `n` places. Make `n` empty slots. For each word, store its letters in slot number `digit - 1`, counting slots from 0. When every word is placed, join the slots with single spaces.

Each word is handled once, so this takes O(n) time, with O(n) space for the slots. No comparisons between words are needed, which is why it is the better method.

Walk through the same sentence. `Dogs4` goes to slot 3, `cats1` to slot 0, `bird3` to slot 2 and `fish2` to slot 1. Read the slots in order and you get `cats fish bird Dogs`.
