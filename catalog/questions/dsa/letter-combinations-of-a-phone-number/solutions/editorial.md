## Choose a letter for each digit

Read the digits from left to right and keep the word built so far. The first digit has a few letters. For each one, add it to the word, then handle the next digit the same way. When the word has a letter for every digit, keep it. Then take the last letter back out and try the next one.

Each word is one path through the choices, so every word is built exactly once. Each digit has at most four letters, so with n digits the answer holds at most 4^n words, each of length n. The time is O(n × 4^n), and most of that is writing out the answer. The extra space, besides the answer, is the word in progress and the call stack, both O(n).

An empty string has no digits, so the walk ends at once with no words. The answer is an empty list.

Walk through `72`, the first example. Start with the digit 7, which has p, q, r and s.

| Word so far | What happens next |
|---|---|
| p | Add a, b and c from the digit 2. Keep pa, pb and pc. Take p back out. |
| q | Keep qa, qb and qc the same way. |
| r, s | Keep ra, rb, rc, sa, sb and sc. |

That is 4 × 3 = 12 words, each made of two letters.
