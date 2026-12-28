## Slide each digit into place

A sort can cover any piece of `s`, and you may use as many sorts as you like. That is far too many choices to try. So look for something no sort can change.

Take a small digit that stands somewhere in front of a bigger one. A sort that holds both leaves the smaller one in front. A sort that holds only one of them can't carry it past the other. So a smaller digit in front of a bigger one stays in front for ever.

The other way round is possible. If a bigger digit stands right before a smaller one, sorting just those two swaps them. So **a digit can move left past bigger digits, and only past bigger digits**. The picture below shows both ways round, and two equal digits.

<figure data-figure="one-sort"></figure>

That is enough to build `t` from left to right. Find the digit that `t` needs next, and slide it left into place. The picture below does this for `s = 415323` and `t = 142533`. Watch the purple digits: they are always bigger than the blue one.

<figure data-figure="slide"></figure>

To find the digit, scan the digits not placed yet and skip every bigger one. The first that isn't bigger must be the one we need. If it is smaller, it blocks the way for good. The next picture shows that on the second example.

<figure data-figure="stuck"></figure>

If the scan reaches the end, `s` has no copy of that digit left. The answer is then also false.

Each digit of `t` may scan and shift the whole string. That is O(n²) time, up to about 10 billion steps for 100,000 digits. The working copy of `s` takes O(n) space.

## Match each digit to its first unplaced copy

Sliding never changes the order of the digits that still wait. So we don't have to move anything. The positions in the original `s` already say who stands in front of whom.

A digit of `t` can be placed when no smaller digit that still waits stands to the left of it. Two facts make that quick to check:

- Equal digits never need to pass each other, so always take the first copy that still waits.
- For each smaller digit, only its first waiting copy matters. If that one is to the right, the later ones are too.

So keep a list of positions for each digit from 0 to 9, and count how many of each list are used. In code these are `pos` and `used`. This is a greedy method with one queue of positions per digit: a queue is a list you take from the front only.

The picture below checks `s = 415323` and `t = 142533` again. Watch the orange digits, the smaller ones that still wait. None is ever to the left of the blue one.

<figure data-figure="lists"></figure>

On the second example, one is. The 5 still waits at position 0 when `t` asks for the 8 at position 2.

<figure data-figure="blocked"></figure>

### Why it's correct

Suppose a smaller digit waits in front of the one `t` needs. In `t` the bigger digit comes first, and no sort can bring that about. So false is right.

Otherwise everything that waits in front is bigger, and the digit can slide past it. If this works for every digit, the slides themselves turn `s` into `t`. So true is right.

### The trap

A digit that has been placed no longer blocks anything. The wrong check below forgets that. It compares with every smaller digit in front, and says false for `s = 1023` and `t = 1023`, two equal strings.

<figure data-figure="placed-blocks"></figure>

### Cost

Building the lists takes one pass over `s`. Each digit of `t` then looks at the front of at most nine other lists. That is about `10 × n` steps, so O(n) time. The lists hold every position once, which is O(n) space.
