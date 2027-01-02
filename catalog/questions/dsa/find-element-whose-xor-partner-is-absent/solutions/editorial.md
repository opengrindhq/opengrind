## Check each partner by scanning

Working out a partner is easy: it is the number XOR `k`. The hard part is knowing whether that partner is anywhere in the list.

First, see why numbers pair up at all. XOR with `k` flips the digits where `k` has a 1. Do it twice and every digit is back where it began. The picture below does this to 4, with `k = 3`.

<figure data-figure="flip"></figure>

So if 7 is the partner of 4, then 4 is the partner of 7. And `k` is at least 1, so some digit always flips: no number is its own partner. That leaves every number in a pair, except one.

The simplest way to find that one is to search. For each number, work out its partner and compare it with the list from the left. Stop when the partner turns up. If the search reaches the end, this number is the answer.

The picture below runs this on the first example. Each row of the grid is one number's search. Watch the last row, where every cell is a miss.

<figure data-figure="scan"></figure>

It is correct, because a partner can't hide from a search of the whole list. But every number starts a new search from the left. With 100,000 numbers in random order, that is about 5 billion comparisons. This is O(n²) time and O(1) space.

## Look up partners in a set

The scan keeps asking the same kind of question: is this value in the list? It reads the list again for every answer.

So read the list once and put every number in a hash set. A hash set can say whether it holds a value in one step, however many values it has. Then go through the numbers again and look up each partner.

1. Found: this number has its partner, so it isn't the answer. Move on.
2. Not found: return this number.

The picture below runs this on the same list. The whole row of searching from before is now one lookup. At the last step, 9 asks for 10 and nothing in the set turns orange.

<figure data-figure="lookup"></figure>

### Why it is correct

The set holds every number before the first lookup. So if a partner isn't in the set, it isn't in the list. The question promises exactly one such number, so the first one we find is the answer.

Filling the set as we go would break this. In the first example, 4 looks for 7 first. If 7 isn't in the set yet, 4 looks alone and is returned by mistake.

Another slip is adding `k` in place of XOR. On `nums = [5, 6, 12]` with `k = 3`, the partner of 5 is `5 XOR 3 = 6`, which is there. But `5 + 3 = 8` is not, so that code returns 5. The answer is 12.

### Cost

Each number is added once and looked up at most once. Both take constant time on average, so this is O(n) time. The set holds all `n` numbers, so it is O(n) space.

### Without the set

An interviewer may ask for O(1) space. XOR all the numbers together. Each pair leaves just `k`, because `a XOR (a XOR k) = k`, and two `k`s cancel out.

There are `(n - 1) / 2` pairs. If that count is even, the total is the answer. If it is odd, one `k` is left over, so XOR the total with `k`. In the first example there are two pairs, and the total is 9.

This leans on the promise of exactly one unpaired number. The set doesn't need it to find a number with no partner.
