## Make every move and count

The rule for one move is long, but it is only bookkeeping. What's hard is the number of moves. The simplest way is to do what the question says: make a move, count it, and stop when the string is sorted.

The picture below runs this on `cbab`. Under the string is every string its letters can spell, in alphabetical order. Watch where each move lands.

<figure data-figure="every-move"></figure>

Every move steps back by exactly one. That is no accident:

- The move leaves the longest front it can unchanged.
- At the next place it puts the largest smaller letter found behind it, which is the smallest step down.
- The rest was in its earliest order, so reversing it gives the latest one.

No string fits between the old one and the new one. The move is known as the previous permutation.

This is correct, but look at how far there is to go. Five letters can already need 59 moves, and 20 different letters can need about 2.4 billion billion. Each move costs O(n) time, so the total is O(n × answer). It needs O(n) space.

## Count the arrangements before the string

If each move steps back over one string, the number of moves is the number of strings before `s`. So we never need to make a move. We only need to count.

### Count in blocks

Take any string that comes before `s`. Read both from the left until they differ. There it has a smaller letter than `s`.

So stand at each place of `s` in turn, and keep the letters before it. Any smaller letter that is still unused could stand here instead. Behind it, the letters left can go in any order. If they were all different, `k` of them would have `k × (k - 1) × ... × 1` orders. That is `k` factorial, written `k!`.

The product counts a whole block at once: smaller letters times orders behind.

### Equal letters are counted too often

`cbab` has two b's, and swapping them changes nothing. The picture below counts them as if they were different, written `b` and `B`.

<figure data-figure="counted-twice"></figure>

It returns 20, and the answer is 10. Two equal letters have 2 orders, so each string was counted 2 times. In general, `c` equal letters have `c!` orders. So divide each product by `c!` for every group of equal letters still unused, the letter at this place included.

The picture below runs the right count. Watch the 18 become 9 at the first letter.

<figure data-figure="count-before"></figure>

### Dividing under the modulus

The factorials are huge, so we keep only their remainders modulo `p = 10^9 + 7`. But a remainder can't simply be divided. Take 7 as a small modulus and work out 10 ÷ 2. The remainder of 10 is 3, and 3 ÷ 2 is not whole.

Multiply by the inverse instead: the number that gives 1 when multiplied by 2. Modulo 7 that is 4, since 2 × 4 = 8 leaves 1. Then 3 × 4 = 12 leaves 5, which is right.

Because `p` is prime, the inverse of `x` is `x^(p - 2)` modulo `p`. This is Fermat's little theorem. The code finds the inverse of `n!` with one fast power. It then gets the other inverse factorials by multiplying down from it.

### Why it is correct

Every string before `s` first differs from it at exactly one place, so it is counted there and nowhere else. A string after `s` has a larger letter at that place, so it is never counted. The division leaves each string counted once.

Work out each division before marking this place's letter as used. On `bbaa`, using it up first gives 8, and the answer is 5.

### Cost

The factorials and their inverses take O(n) time. Each place then looks at 26 letter counts, which is constant work. So the total is O(n) time, about 78,000 small steps for 3,000 letters. The two factorial lists take O(n) space.
