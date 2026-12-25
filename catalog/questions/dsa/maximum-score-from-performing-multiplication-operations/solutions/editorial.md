## Try every order of ends

Each turn offers only two values. But taking one changes what the later turns can reach.

A tempting rule is to take the better product each turn. The picture below runs it on the last example. Watch the 5: it goes on the first turn, and the biggest multiplier comes last.

<figure data-figure="better-now"></figure>

That scores 21, but the answer is 28. The rule fails because it never asks what a take leaves behind.

So ask for both ends. The score from taking an end has two parts: its product now, and the most the later turns can add to it. The second part is the same question on a shorter list. Work out both totals and keep the larger.

The picture below draws every list the first two takes can leave. The lowest boxes are answered first. Watch for the two orange boxes.

<figure data-figure="every-order"></figure>

This is correct, because every order of ends is tried. But each turn doubles the boxes. With 300 turns that never finishes. The time is O(2^m), and the space is O(m) for the calls waiting on each other.

## Keep the best score for each front count

The two orange boxes hold the same values, -2 and 1. One route took the front and then the back. The other took the back and then the front.

What is left is always one unbroken block. After `t` turns, `i` takes from the front mean `t - i` takes from the back. So `t` and `i` together fix the block. The order of the takes doesn't matter.

Two routes that meet at the same `t` and `i` can add exactly the same from there on. So the one with the smaller score can never catch up. Drop it.

That leaves one score to keep for each front count. After `t` turns there are only `t + 1` of those, not `2^t` routes.

In the picture below, each line of the grid is one more turn, and each column is a front count. From the purple box, a front take leads to the blue box and a back take to the orange one. The box waits for both ways in before it shows a score.

<figure data-figure="front-counts"></figure>

Look at the line after two turns: 9, 7, 8. The leader is 9, but the best route goes through the 8. A smaller score can still win from a different block, so every column must be kept. Only scores in the same box may be compared.

Keeping the best score for each state, and building the next line from it, is dynamic programming.

### Finding the back value

When `i` values are gone from the front, `t - i` are gone from the back. So the next back value is `nums[n - 1 - (t - i)]`. The front value is `nums[i]`.

### Boxes nothing has reached

A new line starts out filled with a very low number, not 0. Scores can be negative, and a 0 would beat a real score. On `nums = [7]` with `multipliers = [-5]`, that mistake returns 0, but the answer is -35.

### Cost

Turn `t` works through `t + 1` boxes, with two sums for each. Over `m` turns that is about m²/2 boxes, so the time is O(m²). For 300 turns, that is about 45,000.

Each line reads only the line before it, so two lines are enough: O(m) space. The length of `nums` doesn't matter, because only its first `m` and last `m` values can ever be taken.
