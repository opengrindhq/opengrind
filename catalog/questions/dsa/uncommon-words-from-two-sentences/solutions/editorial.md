## Count each word across both sentences

A word is uncommon exactly when it appears once in total across both sentences. If it appears in both, its total is at least two. If it appears twice in one sentence, its total is at least two too. So one number per word decides everything.

Join the two sentences with a space, split them into words, and count each word. Keep the words whose count is one. Counting takes O(n + m) time and space, where n and m are the lengths of the two sentences. This is the one to use.

A slower idea is to compare each word with every word in both sentences. That repeats the same work over and over and is fine only for short sentences.

On the first example, `s1 = "red blue red"` and `s2 = "green blue"`:

| Word | Count |
|---|---|
| red | 2 |
| blue | 2 |
| green | 1 |

Only `green` has a count of one, so the answer is `["green"]`.
