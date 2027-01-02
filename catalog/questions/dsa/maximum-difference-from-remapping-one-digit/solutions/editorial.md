## Make every change

One change can touch several places at once, because every copy of the digit moves together. So it isn't clear at first which digit to pick.

The simplest way is to try them all. Take each digit of `num`, and replace all its copies with 0, then 1, and so on up to 9. Keep the largest result and the smallest. Digits that aren't in `num` can be skipped, because replacing them changes nothing.

The picture below does this for 9109. Each step fills one column. Watch where the smallest and the largest result of a column land.

<figure data-figure="every-change"></figure>

This is correct, because no change is left out. A number here has at most nine digits, and each can become ten digits, so that is at most 90 results. The work has a fixed limit, which makes it O(1) time and O(1) space.

It is fast enough. But the grid shows a pattern that lets us make only two changes.

## Two greedy remaps

In every column, the smallest result is at the top and the largest at the bottom. Raising a digit to 9 beats raising it to anything less, and dropping it to 0 beats dropping it to anything more. So the only thing left to choose is which digit to change.

To compare two numbers of the same length, read them from the left. The first place where they differ decides, whatever comes after it. That answers both halves:

- **Largest:** raise the first digit that isn't 9. The nines before it can't go any higher.
- **Smallest:** drop the first digit to 0. It is never 0 already, because `num` doesn't start with a zero.

Taking the best choice at the first place that matters, and never going back, is called a greedy approach.

The picture below reads 9109 once and writes both numbers as it goes. Beside them is the grid of every change, left blank. Watch each column get crossed out without its results being worked out.

<figure data-figure="two-changes"></figure>

### Why it's correct

Look at the first digit below 9. Any other change leaves that place smaller than 9, or lowers a 9 before it. Either way it loses at that place or sooner, so no later digit can make up for it. The smallest number works the same way: every other change leaves the first place at 1 or more.

If every digit is 9, nothing can be raised. The largest result is then `num` itself.

The tempting mistake is to use the first digit for both halves. On 9191 the first digit is already 9, so the "largest" stays 9191 and the answer comes out as 9090. Raising the 1 gives 9999, and 9999 − 0101 is 9898.

### Cost

One pass reads each digit once and writes two digits. With at most nine digits that is O(1) time. The two results are at most nine digits long too, so the space is O(1).

If `num` could have `d` digits, this pass would take O(d) time. Making every change would take O(d²), because it writes up to 10 × `d` results of `d` digits each.
