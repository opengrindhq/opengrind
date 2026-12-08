## Split, change each word, and join

Every word follows its own rule, and the rule depends only on the word's first letter and its place in the sentence. So the sentence can be handled one word at a time.

For each word, check its first letter against the vowels, in either case. A vowel start gets `ma` added to the end. Any other start moves its first letter to the end, keeps that letter's case, and then adds `ma`. Finally, add one `a` for each place the word holds: the first word gets one, the second gets two, and so on. Put single spaces between the results.

On `Owls hoot at night`:

- `Owls` starts with a vowel, so it becomes `Owlsma`, then one `a`: `Owlsmaa`.
- `hoot` moves its `h` to the end to give `ooth`, then `ma` and two `a`s: `oothmaaa`.
- `at` starts with a vowel, so it becomes `atma`, then three `a`s: `atmaaaa`.
- `night` moves its `n` to the end to give `ightn`, then `ma` and four `a`s: `ightnmaaaaa`.

The sentence has n characters and w words, with w at most about n/2. Each word is handled once, and building its output takes time in proportion to its length plus its place. The place-count a's add up to about w²/2 in all, so the output can be much longer than the input. The time and the space are both O(n + w²), which is O(n²) in the worst case. With n at most 150 that is a few thousand characters.
