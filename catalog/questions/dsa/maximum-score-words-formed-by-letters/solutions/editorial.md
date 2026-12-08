## Try every collection of words

There are at most 14 words, so there are at most 2^14 = 16,384 collections. For each collection, count the letters its words need, check that the supply covers them, and add up the scores. Keep the best total among the collections that fit. The empty collection scores 0.

This is correct and simple. Each collection costs up to 14 × 15 steps of counting, so the work is O(2^n · n · L) for n words of length up to L.

## Walk the words with the letters counted

The same collections can be explored more cleverly. Go through the words in order, and at each word make a choice: take it or leave it.

To take a word, its letters must still be free. Take them from the supply, add the word's score, and move on to the next word. When that branch is finished, give the letters back and try leaving the word out. If a word needs a letter the supply has run out of, that branch stops at once, so many collections are never built.

A word that does not fit is only skipped, never a reason to stop: a later word may still fit. The best total is recorded at every step.

This still visits up to 2^n collections in the worst case, but each step is cheap and dead branches are dropped early. With at most 14 words, the work is O(2^n · L).

Walkthrough on the first example, `words = ["ab", "bd", "ac"]` with letters `a, b, c, d, b`, where `a` scores 1, `b` scores 2, `c` scores 3 and `d` scores 4. The words score 3, 6 and 4.

| Collection | Letters needed | Fits? | Score |
|---|---|---|---|
| none | none | yes | 0 |
| ab | a, b | yes | 3 |
| ab, bd | a, b, b, d | yes | 9 |
| ab, bd, ac | a, a, b, b, c, d | no, needs two a's and only one is supplied | — |
| ab, ac | a, a, b, c | no, two a's | — |
| bd | b, d | yes | 6 |
| bd, ac | a, b, c, d | yes | 10 |
| ac | a, c | yes | 4 |

The best fitting collection is bd with ac, for 10. The walk finds it by taking bd, then taking ac, while the branch that takes ab first is cut short when it reaches ac.
