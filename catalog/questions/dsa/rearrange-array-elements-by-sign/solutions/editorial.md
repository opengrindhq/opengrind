## Move the next value with the right sign

Making the signs take turns is easy. Keeping each sign's values in order while you do it is the hard part.

Fill the places from the left. An even place needs a positive value, and an odd one a negative value. Look right from that place for the first value with the needed sign. Take it out and insert it there. The values it passes shift one place right.

The value that moves passes only values of the other sign. So no two values of one sign ever trade order, and the answer is correct.

The picture below runs this on `nums = [1, 2, 3, -4, -5, -6]`. Watch the grid: each blue cell is one look.

<figure data-figure="move-forward"></figure>

The same positives are passed over again and again. With 200,000 values, all positives first, that is about 5 billion looks. The moves shift values as well. This is O(n²) time. Beyond the output it needs only a few variables, so O(1) space.

## Split by sign, then weave

We don't have to search. The order between a positive and a negative is free to change. Only the order within each sign must hold. So the two signs can be handled apart.

Read the list once. Add each positive value to one list and each negative value to another. Both lists fill in reading order, so each sign keeps its order. Then weave them: one positive, one negative, and repeat.

In the picture below, watch the two lists fill first. Then each step takes one pair.

<figure data-figure="two-lists"></figure>

The counts are equal, so both lists end together and no value is left over. A positive goes first in every pair, so the signs take turns.

Each value is read once and woven in once, which is O(n) time. The two lists hold `n` values between them, so this takes O(n) space.

## Write straight to even and odd places

In the woven answer, the positives sit at places 0, 2, 4 and so on. The negatives sit at 1, 3, 5. So we know where a value goes the moment we read it, and the two lists aren't needed.

Keep two places in the answer. `even` is the next free even place, and `odd` is the next free odd one. A positive value is written at `even`, and a negative value at `odd`. Then that place moves on by two.

In the picture below, watch which of the two moves at each step. The gray zeros are places not filled yet.

<figure data-figure="free-places"></figure>

Two places that move the same way through one list are a form of two pointers.

### Why it is correct

Even places only get positives, and odd places only negatives, so the signs take turns. Each kind of place fills from left to right, so each sign keeps its order. The list has as many even places as positives, so nothing runs past the end and no gap is left.

`even` starts at 0 whatever the input starts with. On `nums = [-7, 4, -2, 9]`, starting with the first sign seen would put -7 in front. The answer must start with 4.

### Why not swap values into place

It is tempting to fix each wrong place with one swap. The picture below tries that on the first picture's list, `[1, 2, 3, -4, -5, -6]`.

<figure data-figure="swap-trap"></figure>

The signs come out right, but the 2 ends up behind the 3. A swap sends a value back past others of its own sign, and nothing returns it to its turn.

### Cost

Each value is read once and written once, so this is O(n) time. Beyond the output it stores only `even`, `odd` and the reading place, which is O(1) space.
