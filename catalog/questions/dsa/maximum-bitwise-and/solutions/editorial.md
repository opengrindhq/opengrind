The two largest numbers don't always make the largest AND. An AND has a one only where every chosen number has a one, so what matters is which bits the numbers share.

## Check every pair

We may choose a group of any size. But adding a number to a group can only clear bits of the AND, never set one. So no group beats the best pair inside it, and pairs are enough.

The simplest way is to work out the AND of every pair and keep the largest. The picture below does this for `nums = [10, 13, 7, 11]`. Each step fills one cell of the grid of pairs.

<figure data-figure="every-pair"></figure>

No pair is skipped, so the answer is right. Notice that 13, the largest number, is not in the best pair.

### Cost

With `n` numbers there are `n(n - 1) / 2` pairs. That is O(n²) time and O(1) space. For 1,000 numbers it is about 500,000 pairs, which is fast enough here. For 100,000 numbers it would be about 5 billion.

## Keep bits from the top while two numbers still have them

Instead of asking which pair is best, ask which bits the answer can have.

**A bit is worth more than all the bits below it together:** 8 is more than 4 + 2 + 1. So if two numbers share the 8, their AND beats every AND without it. The answer must have the 8.

That also rules numbers out. Choosing a number without the 8 would clear that bit. So cross the number out, and judge the next bit only on the numbers still in.

The picture below runs this on the same numbers. Watch the 4: two numbers have it, but one of them is already out.

<figure data-figure="top-down"></figure>

Checking every pair worked out six ANDs. Here four tests settle the last four bits, and the five losing pairs are crossed out without working out any of them.

The code never removes a number. It keeps `answer`, the bits kept so far, and adds the next bit to get `candidate`. A number is still in and has the new bit when it has every bit of `candidate`. That is the test `(x & candidate) == candidate`. A number with extra bits passes too, as it should.

Settling each bit for good, from the most valuable down, makes this a greedy algorithm. The value used to test for certain bits, here `candidate`, is called a bit mask.

### Why nothing is missed

A bit is kept when at least two numbers have it along with every bit kept before. Choosing two of those gives a larger AND than any choice without the bit. A bit is left out when fewer than two numbers still in have it. Then no choice can have it and keep the higher bits as well.

So after the last bit, at least two numbers contain all of `answer`, and no AND is larger.

The near miss is to judge each bit on the whole list. In the example, the 8, the 4, the 2 and the 1 each appear in two numbers or more. That suggests 15, but no number in the list is even that large. The right answer is 10.

### Cost

Values go up to 10⁹, which is below 2³⁰, so there are 30 bits to try. Each one takes a pass over the list. That is O(30 · n) time, which is 30,000 tests for 1,000 numbers. We store only a few integers, so it is O(1) space.
