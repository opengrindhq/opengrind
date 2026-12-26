## Grow the number

There is only one repunit of each length, so we can try them in order. The hard part is their size. For `k = 99991` the answer has 49,995 digits.

The direct way builds each repunit in full: multiply the last one by 10 and add 1. Then divide it by `k` and see what is left over. That amount is the **remainder**, and `k` divides the number when it is 0.

The picture below does this for `k = 7`. Watch the orange digits, which an earlier step had already divided.

<figure data-figure="grow"></figure>

If there is an answer, it has at most `k` digits. The next part shows why. So the search tries at most `k` lengths, but each one divides a longer number. That adds up to about k²/2 digits. For `k` near 100,000 it is 5 billion, so the time is O(k²). The number itself takes O(k) space.

## Walk the remainders

Can we use the last division instead of starting again? Look at how 11 becomes 111. It is ten copies of 11, plus 1. The picture below draws that, then takes a whole 7 out of every copy.

<figure data-figure="ten-copies"></figure>

Each 11 is one 7 and 4 left over. Ten copies hold ten 7s, and those can never leave anything over. **Only the 4 matters for the next step.** Ten 4s plus 1 is 41, which leaves 6. Dividing 111 by 7 leaves 6 too.

So forget the repunit and keep only its remainder, starting at 0. Each new digit turns it into `(rest * 10 + 1) % k`. The picture below runs this for `k = 7`. The remainders match the first picture's, and no long number was built.

<figure data-figure="carry"></figure>

### When to give up

For `k = 6` no repunit works, because every one is odd. The code doesn't need to know that. Watch where the arrows go.

<figure data-figure="circle"></figure>

Each remainder decides the next one. So once a remainder comes back, everything after it repeats too.

There are only `k` possible remainders, 0 to `k - 1`. If `k` lengths pass without a 0, they used only the other `k - 1`, so one came up twice. The walk is going round a circle without 0 in it, and we can return `-1`.

### Where near misses go wrong

**Stopping one length short.** The answer can be exactly `k` digits long. For `k = 9`, the test `nine-length-equals-k`, the walk visits every other remainder before it reaches 0. The picture below shows a loop that ends at `k - 1`.

<figure data-figure="stop-early"></figure>

**Keeping the whole repunit in a 64-bit integer.** From 21 digits on it no longer fits, and the stored value is wrong. On `long-answer-wraps`, where `k = 99999`, that version returns `-1`. The answer is 45.

### Cost

Each length takes one multiplication, one addition and one division, on numbers of at most a million. There are at most `k` lengths, so the time is O(k). We keep one remainder and the length, so the space is O(1).
