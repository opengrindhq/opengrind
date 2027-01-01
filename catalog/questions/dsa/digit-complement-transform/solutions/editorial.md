## Change the digits as text

Changing one digit is easy: 4 becomes 9 − 4 = 5. The hard part is that `n` is one number, not a list of digits. We have to take it apart, and put the new digits back in the same order.

Text gives us the digits for free. Write `n` as text, change each character from left to right, and join the new ones. The picture below does this on the first example. Each new digit lands right under its old one.

<figure data-figure="as-text"></figure>

The last step matters: read the joined text as an integer. For `n = 90` the text is `09`, and the integer is 9. Returning the text itself would keep the zero.

With `d` digits, this takes `d` steps. The number of digits grows like the logarithm of `n`, so that is O(log n) time. The two texts hold `d` characters each, so it is O(log n) space. We can do without them.

## Map each digit into its place

Each digit changes on its own, and its new digit keeps its place. So the answer is a sum: each new digit times 1, 10, 100 and so on. We can build that sum with arithmetic alone.

The remainder `rest % 10` is the last digit. Subtract it from 9, multiply by its place, and add it to the total. Then divide `rest` by ten to drop that digit, and multiply `place` by ten for the next one.

The picture below walks the first example. Watch the blue column move left while the total grows from the right.

<figure data-figure="by-place"></figure>

The four digits add 5, 60, 700 and 8000, which makes 8765.

### Why it's correct

The loop meets every digit of `n` once, and `place` always matches the digit in hand. So each new digit is added exactly where its old one stood.

A 9 at the front needs no special case. Its new digit is 0, and 0 times any place adds nothing. The picture below runs 90.

<figure data-figure="nine-in-front"></figure>

### The trap: the order

Another loop looks almost the same. It multiplies the total by ten and adds the new digit, with no `place`. That is right when digits come from the left. Here they come from the right, so the last digit goes in first and ends up in front. The picture below runs it on `n = 50`.

<figure data-figure="reversed"></figure>

### Cost

There is one pass for each digit, at most nine here. So the time is O(log n). Only a few numbers are kept, which is O(1) space.

### A shortcut

Each old digit and its new digit add up to 9. So `n` and the answer add up to a row of nines as long as `n`: 1234 + 8765 = 9999. You can build that row of nines and subtract `n`. It costs the same, because the nines also take one step per digit.
