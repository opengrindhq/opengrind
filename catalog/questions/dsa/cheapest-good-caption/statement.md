A caption is good when every run of equal letters in it is at least three letters long. For example, `xxxyyy` and `mmmmnnn` are good, while `pqqrr` and `ddddx` are not.

<figure data-figure="question"></figure>

In one operation you pick any position and move its letter one step through the alphabet: to the letter just before it, or to the letter just after it. A letter cannot move before `a` or after `z`.

Turn `caption` into a good caption with the fewest operations, and return that good caption. If several need the same fewest number, return the one that comes first in dictionary order. If no good caption can be reached, return an empty string.

## Constraints

- `1 <= caption.length <= 5 * 10^4`
- `caption` has only lowercase English letters.
