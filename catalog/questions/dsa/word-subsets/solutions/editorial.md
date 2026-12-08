## Compare each pair

Take each word from `words1`, count its letters, and test it against each word from `words2`. A pair check is cheap, but there are as many pairs as the two list lengths multiplied together. With 10,000 words in each list, that is 100 million checks, each doing letter counting. This is correct but O(N M L) time. It is too slow at the limits.

## Merge the requirements

A first-list word covers the whole second list exactly when it meets one combined requirement. For each letter, take the largest count that any second-list word asks for. Call that the requirement. Then count the letters of each first-list word once and compare it with the requirement.

Building the requirement takes O(M L) time, since each second-list word is counted once. Checking a first-list word takes O(L + 26) time, comparing 26 letter counts at the end. The total is O(N (L + 26) + M L) time, and O(26) extra space beyond the output.

Take `words1 = ["tea", "tee", "stone"]` and `words2 = ["ee", "t"]`. The requirement is two e's and one t, since `ee` asks for two e's and `t` asks for a t. Now "tea" has one e, so it fails. "tee" has two e's and a t, so it passes. "stone" has one e, so it fails. The answer is `["tee"]`.
