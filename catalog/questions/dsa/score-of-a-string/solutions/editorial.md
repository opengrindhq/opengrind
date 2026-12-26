## Add up neighbouring gaps

The score looks like a fact about the whole word. It is really many small sums, one for every two letters side by side.

Take one of those sums. In `cabbage`, the first two letters are `c` and `a`. Their character codes, the numbers a computer stores for them, are 99 and 97. The gap is 99 − 97 = 2, and no other letter in the word can change it.

So each gap can be measured once, added to a total and forgotten. That takes one walk through the word. At each letter from the second on, compare its code with the code of the letter before it.

The picture below runs this on `cabbage`. Watch the brace on the alphabet: the gap is the distance between the two letters, whichever comes first in the word.

<figure data-figure="gaps"></figure>

### Why it's correct

A word of `n` letters has `n - 1` places where two letters touch. The walk stops once at each of them, because every letter after the first has exactly one letter before it. So no gap is missed and none is added twice.

### Two easy mistakes

A gap is a distance, so it can't be negative. If you subtract without taking the absolute value, going back in the alphabet cancels going forward. On `cabbage` the sum becomes −2 + 1 + 0 − 1 + 6 − 2 = 2, not 12. All that survives is the last code minus the first. On the test that walks the alphabet from z down to a, it gives −25 when the answer is 25.

The alphabet doesn't wrap round either. The letter `z` has code 122 and `a` has code 97, so they are 25 apart, not 1.

### Cost

The walk makes `n - 1` stops with a fixed amount of work at each, so it takes O(n) time. It keeps only the total and the two codes being compared, so it takes O(1) space. No approach can do less work in the worst case. In a word of all `a`, changing any one letter changes the score, so every letter must be read.
