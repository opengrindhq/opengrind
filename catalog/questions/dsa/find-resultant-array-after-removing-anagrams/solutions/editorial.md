## Sorted-letter key, keep when it changes

Two words are anagrams exactly when their letters, sorted into order, come out the same. Call that sorted form the key of the word. Words with the same key are anagrams of each other, and words with different keys are not.

The rule deletes a word only when it matches the word before it. After a deletion the word before is the same one, because a deleted word has the same key as the word kept before it. So the list breaks into runs of equal keys, and each run keeps only its first word.

Walk the list once. Keep a word when its key differs from the key of the last word kept. Otherwise it is in the same run, and it goes.

Take `["tea", "eat", "ate", "nap", "pan", "pan"]`. The keys are `aet`, `aet`, `aet`, `anp`, `anp` and `anp`. The first word is kept. `eat` and `ate` match the last key, so they go. `nap` has a new key, so it is kept. The two `pan` words match it, so they go. The result is `["tea", "nap"]`.

Sorting each word takes O(L log L) for a word of length L, and this runs for each of the n words. That is O(n * L log L) time. The result list holds up to n words, so space is O(n * L), and beyond the result the pass only needs the key of the last word kept.
