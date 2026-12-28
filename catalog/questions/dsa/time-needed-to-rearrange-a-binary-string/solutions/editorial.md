## Simulate each second

The rule for one second is easy. What is hard to see is how many seconds it takes, because many 1s move at the same time and get in each other's way.

The simplest way is to play it out. While the string still has a `01`, scan it from left to right and swap every `01` into `10`. Count one second for each scan.

The picture below does this on the first example. Each row is the string one second later.

<figure data-figure="each-second"></figure>

One detail matters. After a swap, the scan jumps past both letters. Without the jump, it meets the same 0 again and can swap it a second time. On `011` the 0 would pass both 1s in one second. That gives 1, but the answer is 2.

Each scan looks at all `n` letters, and there can be `n - 1` scans. Five hundred 0s followed by five hundred 1s take 999 seconds. So this is O(n²) time, and O(n) space for the copy of the string. It passes for 1,000 letters, but it does a lot of work to learn one number.

## One pass with a running count of zeros

Stop watching the whole string and follow one 1. It moves left, one place a second, and it must pass every 0 in front of it. The 1s never pass each other, so each has a fixed final place. Call that place its home.

The string is finished when the last 1 is home. So when does each 1 get home?

The picture below plays out the third example and follows three 1s. Watch the orange one in the first second.

<figure data-figure="follow-ones"></figure>

Two things decide when a 1 gets home:

- **The zeros in front of it.** It passes at most one each second, so it needs at least that many seconds.
- **The 1 ahead of it.** Its home is right behind that 1's home. That place is only free once the 1 ahead is home, so it arrives at least one second later.

The time is the later of the two. The next 1 needs only this time and the zeros so far, so one pass over the string is enough. The picture below works out every time on the same string.

<figure data-figure="home-times"></figure>

The times for the 1s that move are 1, 2 and 4, just as the rows showed. Each time is later than the one before, so the last one is the answer.

### Why the later of the two is exact

A 1 that is never blocked passes a 0 every second, so it takes exactly as many seconds as it has zeros in front.

Now take a 1 that is blocked. The last time that happens, it stands right behind the 1 ahead. From then on it makes the same moves one second later, so it gets home exactly one second after it.

### The trap

It is tempting to return the largest number of zeros in front of any 1. That forgets the waiting. On `011` both 1s have one 0 in front, so it returns 1. But after one second the string is `101`, which still has a `01`. The answer is 2.

A 1 with no 0 in front must be skipped. It never moves, so it adds no second. On `1111000`, counting those 1s returns 4 instead of 0.

### Cost

Each letter is read once, with constant work, so this takes O(n) time. Only two numbers are kept, so it takes O(1) space.
