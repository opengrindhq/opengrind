## Try every change

An operation can touch any digit and write any other. It is hard to see at once which two operations leave the widest gap.

Start with one thing that makes it easier. Both operations begin from the original number, so they don't affect each other. The gap is widest when `a` is the largest result and `b` is the smallest. That makes two separate searches.

We can run both searches by trying everything. Take each digit `x` of the number and replace it with each digit from 0 to 9. Skip a result that starts with 0. Keep the largest and the smallest of the rest.

The picture below does this for 4731, one digit at a time. Each column belongs to one digit of the number. Watch which column holds the largest and the smallest result.

<figure data-figure="every-change"></figure>

This is correct, because every useful change is tried. A digit that isn't in the number changes nothing, and that result is in the grid too.

For `d` digits there are 10 × `d` results, and building each one copies `d` digits. That is O(d²) time and O(d) space. With at most nine digits it is quick. But three of the four columns were wasted work.

## One change for the largest, one for the smallest

Every result has as many digits as `num`. Two such numbers are compared from the left, and **the first place where they differ decides**. So for each result, change the leftmost digit that can move the right way, and move it as far as it goes.

In 4731, the leading digit can go both ways. The picture below lines up some of the results by place. Watch the front digit.

<figure data-figure="first-place"></figure>

Some leading digits can't move the way we want. Then we walk to the right until one can.

### The largest result

A 9 can't go up. So find the first digit that is not 9, and turn every copy of it into 9. The picture below does this for 99575. Watch both 5s change together.

<figure data-figure="largest"></figure>

If every digit is 9, the number is already the largest result, so `a` is `num` itself.

### The smallest result

A leading digit can't become 0. If it is above 1, turn every copy of it into 1.

If it is already 1, look for a later digit to turn into 0. Two digits have to be passed over. A 0 is as low as it goes. A later 1 can't be lowered alone: its copy in front would become 0 too. So the digit to change is the first one that is neither 0 nor 1. The picture below finds it in 1019.

<figure data-figure="smallest"></figure>

If there is no such digit, as in 1010, then `b` is `num` itself.

Making the best move at the first place that allows one, and never looking back, is called a greedy approach.

### Why it's correct

Every digit before the chosen one is already as good as it is allowed to be. The chosen digit moves as far as it can. Any other operation moves that digit less far, leaves it alone, or makes an earlier one worse. Then it loses at the first place that differs, whatever comes later. The other copies of the digit move the right way too, so they only help.

Two near-misses break on small numbers:

- Changing only the leading digit for the largest result. On 91 it leaves 91 alone, but `a` can be 99. It returns 80 instead of 88.
- Lowering the first digit that is not 1, even a 0. On 1019 it picks the 0 and changes nothing, so it returns 8080 instead of 8089.

### Cost

Each walk reads the digits once, and each replacement copies them once. That is O(d) time for `d` digits. The two results take O(d) space.
