## Drop the fewest smallest digits, then sort

You choose two things at once here: which digits to keep, and what order to put them in. With `n` digits there are 2ⁿ choices of what to keep, before any ordering. Trying them all stops being possible at about thirty digits, and the list can hold 10,000.

The two choices turn out to be separate, and each one is easy alone.

### Only the digit sum matters

Look at what a digit is worth. A 5 in the hundreds place is worth 500, which is 495 + 5. The 495 divides by three, so only the 5 itself can leave anything over.

The picture below splits three digits this way, in two different orders.

<figure data-figure="place-values"></figure>

So a number leaves the same remainder as the sum of its digits. The remainder is what is left over after dividing. Order doesn't change it. First we choose digits whose sum divides by three. Then we write them largest first.

### Which digits to take out

If the sum already divides by three, keep everything. If it leaves 1 or 2, the digits we take out must leave that same amount.

More digits make a larger number, so take out as few as possible. The picture below compares every way to do it with one or two digits. Watch the length first, then the first place where two rows differ.

<figure data-figure="which-drop"></figure>

One digit beats two. Among digits with the same remainder, the smallest costs the least. Taking the best small step like this, and never undoing it, is called a greedy choice.

The code counts the copies of each digit, so finding the smallest one takes at most a few looks. Digits with the same remainder are three apart: 2, 5 and 8, for example.

<figure data-figure="one-out"></figure>

### When one digit can't do it

Sometimes no digit leaves the amount we need. Then we take out the two smallest digits of the other kind. Two digits that leave 2 add up to 4, which leaves 1. Two digits that leave 1 add up to 2.

<figure data-figure="two-out"></figure>

Are there always two to take? Yes. Say the sum leaves 1 and no digit leaves 1. Then the whole leftover comes from digits that leave 2. A single one would make the sum leave 2, so there must be at least two. The same holds the other way round.

Stopping after the first try is the usual mistake. On `[2, 5, 3, 6]` it returns an empty string, but the answer is 63.

### Zeros and nothing

A zero adds nothing to the sum, so it is never taken out. If the largest digit kept is a zero, all of them are, and the answer is one zero.

<figure data-figure="only-zeros"></figure>

If no digit is left at all, as with `[8]`, the answer is an empty string. Check for this before looking at the first digit.

### Why it's correct

The digits taken out are as few as possible, so the number is as long as possible. Take out a larger digit with the same remainder instead, and some place gets a smaller digit while no place gets a larger one. And largest first is the best order for any set of digits.

### Cost

Counting reads each digit once, and writing the answer writes each kept digit once. That is O(n) time. There are always ten counts, so the extra space is O(1), besides the answer itself.
