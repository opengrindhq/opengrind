## Compare every pair of places

Collect the places of word1 and the places of word2. Compare each place of word1 with each place of word2, skipping any pair that is the same place, and keep the smallest gap. This is correct, including when the two words are equal, because the skip stops a place from being paired with itself. But with up to 100,000 words, a word that appears thousands of times makes the pairs add up to hundreds of millions. That is O(a × b) time, where a and b count the places of each word.

## Single pass with the latest places

Walk the list once and keep two numbers: the latest place of word1 and the latest place of word2, or -1 if none has appeared yet. At each place:

- If the word is word1 and word2 is different, the closest partner for this place is the latest word2, so measure to it. Then record this place as the latest word1.
- If the word is word2 and word1 is different, do the same the other way round.
- If both words are the same, the closest partner is the previous place of that word. Measure to the latest place, then record this place.

Why only the latest places? Any earlier place of the other word is at least as far away as the latest one, so it can never win.

Take `["tide", "wind", "tide", "sand", "wind"]` with word1 `sand` and word2 `wind`. At index 1, `wind` is seen, and there is no `sand` yet. At index 3, `sand` is seen, and the latest `wind` is at index 1: a gap of 2. At index 4, `wind` is seen, and the latest `sand` is at index 3: a gap of 1. The answer is 1.

The single pass is O(n) time, since each place is visited once, and O(1) space.
