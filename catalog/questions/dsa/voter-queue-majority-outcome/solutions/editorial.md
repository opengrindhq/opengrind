## Play it second by second

A neutral voter waits while two groups walk toward it, one from each side. Who gets there first?

The plain way is to play it out. Keep one row with only the A supporters and one with only the B supporters. Each second, slide the A row one place left and the B row one place right. Then look at every voter still waiting. If a letter has landed on it, that voter is decided.

The picture below plays the fourth example, `-BB---A-`. Watch voter 4 in second 2, when an A and a B land on it together.

<figure data-figure="seconds"></figure>

It is correct, because it does what the question says. But each second moves both rows, and there can be `n - 1` seconds. That is O(n²) time and O(n) space. With 100,000 voters it can take billions of steps.

## Two sweeps for nearest supporters

Stop following the supporters. Stand at one neutral voter instead, and ask who arrives first.

B supporters walk right, so only those on the left can come. They all move at the same speed, so the nearest one arrives first. It needs as many seconds as it has places to walk. For A it is the same from the right.

So each voter needs only two numbers: the distance to the nearest B on its left, and to the nearest A on its right.

One walk from the left finds the first number for everyone. It remembers the latest B it passed. When a new B comes, it is closer to every voter still ahead, so the old one is finished.

<figure data-figure="left-walk"></figure>

A second walk, from the right end, does the same for A.

<figure data-figure="right-walk"></figure>

Now compare the two numbers at each dash. Watch voters 3, 4 and 5: the B is closer, then neither, then the A.

<figure data-figure="decide"></figure>

### When nobody comes

Some voters have no supporter on one side. Their number must never win, so both lists start at `far`, a value larger than any real distance. The pictures show it as ∞.

This also settles a voter that nobody can reach. Both its numbers are `far`, and equal numbers already mean neutral. The first example, `A--B-`, has two such voters.

<figure data-figure="out-of-reach"></figure>

### Why it is correct

A supporter `d` places away lands on the voter after exactly `d` seconds, since nothing blocks it. Supporters further back on the same side land later, when the voter is already decided. So comparing the two nearest gives the same result as playing every second.

Remembering the first B of the walk, and not the latest, breaks this. On `-BB---A-` it measures voter 4 from the B at position 1. That is 3 steps, so the voter goes to A and the answer becomes `TIE`. The right answer is `B`.

### Cost

There are three walks over the row, each with constant work per voter. That is O(n) time. The two lists of distances take O(n) space.
