## Try every cap from the longest board up

The job ends when the busiest painter ends. Give one painter less, and another has to take more. So where do the cuts go?

Turn the question around. Pick a cap, the most length any one painter may take, and ask whether the crew can keep to it. That is easy to check. Hand the boards out in order, and give the open painter each board that fits. A board that would push the total over the cap starts a new painter.

Every board goes to one painter whole, so no cap below the longest board can work. Start there. The picture below does this for the boards 2, 4, 1 and 6 with 2 painters. Watch the last board: it needs a third painter at first, and a cap one unit larger fixes that.

<figure data-figure="hand-out"></figure>

Giving each painter as much as fits is safe. A painter who stops early only leaves more for the ones after. So no other sharing under this cap needs fewer painters. Taking the most you can at each step like this is called greedy.

When a cap needs too many painters, raise it by one and hand the boards out again. The picture below does this for the boards 3, 4, 5 and 6, still with 2 painters.

<figure data-figure="each-cap"></figure>

The first cap that works is the smallest, because every smaller one failed. Multiply it by `unit_time` to turn units of board into time.

But the boards can add up to 10^11 units. With one painter that sum is the answer, and every cap on the way costs a walk over all the boards. That is O(n × S) time, where S is the sum of the boards. Keeping each painter's boards takes O(n) space.

## Binary search over the cap

Look at the painters needed in the last picture. Caps 7 to 10 all needed 3 painters, and we checked each one.

If a cap works, every bigger one works too, because the same sharing still fits. So the caps split once: too small on the left, big enough on the right. One check in the middle settles a whole side.

Keep two caps, `lo` and `hi`, with the answer always between them. `lo` starts at the longest board. `hi` starts at the sum, which one painter could do alone. Then check the middle cap, `mid`.

- If `mid` works, drop every bigger cap. Move `hi` onto `mid`, which may be the answer.
- If `mid` needs too many painters, drop it and every smaller one. Move `lo` to `mid + 1`.

The picture below runs this on the same boards. A crossed-out cap never needs a check.

<figure data-figure="halve-caps"></figure>

Four checks find 11, where going one by one took six. Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A cap is dropped for one of two reasons: it is too small, or a smaller one also works. The answer is neither, so it is never dropped. `mid` is always below `hi`, so each check shrinks the range until one cap is left.

### Three traps

- It is tempting to start `lo` at the average share, the sum divided by `painters`. In `one-big-board` the average is about 250,000, but one board is 1,000,000 long. The count gives that board a painter of its own and never notices that it breaks the cap.
- The search is about length, so `unit_time` stays out of it. Forget it at the end, though, and `unit-time-trap` returns 11 where the answer is 77.
- The cap times `unit_time` can reach 10^17. In `big-product` it is 2 × 10^12, too big for 32 bits. Multiply in 64-bit integers, or `BigInt` in JavaScript, and take the modulus last.

### Cost

Each check is one walk over `n` boards. The range holds at most 10^11 caps, so about 37 checks are enough. That is O(n log S) time. A check keeps only a count and one painter's total, so space is O(1).
