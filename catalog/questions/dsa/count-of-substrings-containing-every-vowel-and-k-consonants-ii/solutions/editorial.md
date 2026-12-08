## Check every substring

Try each start, extend the end one letter at a time, and track which vowels and how many consonants the substring holds. Count it when all five vowels are there and the consonant count is exactly `k`. Stop early once the consonants pass `k`, since more letters only add consonants. The work is still quadratic in the length of the word, about 20 billion steps for 200,000 letters, so it is only usable on short words.

## Count the substrings with at least k consonants, twice

Let `at_least(need)` count the substrings with all five vowels and at least `need` consonants. The answer is `at_least(k) - at_least(k + 1)`: substrings with at least `k` consonants, minus those with at least `k + 1`, leaves exactly `k`.

To compute `at_least(need)`, keep a window `[left, right]` with counts of each vowel and of consonants. For each right end, add its letter, then move `left` forward while the window still has all five vowels and enough consonants. Each time `left` moves past a letter, that start is no longer valid for the right end, and the window stays valid for the starts before it. After the loop, every start before `left` is valid for this right end, so add `left` to the total.

On `aeiouxa` with `need = 0`, the total after each letter is 0, 0, 0, 0, 1, 2, 4. At `u`, `left` moves from 0 to 1, so one start works (total 1). At `x`, `left` stays at 1 and adds 1 (total 2). At the last `a`, `left` moves to 2 and adds 2 (total 4). With `need = 1` the total is 3, so the answer is 4 - 3 = 1, the single substring `aeiou`.

Both passes move the left pointer only forward, so each takes O(n) time and O(1) space, and the whole approach is O(n).
