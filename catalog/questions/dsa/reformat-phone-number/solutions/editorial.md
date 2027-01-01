## Cut blocks off the front

Cutting a phone number into threes is easy. The end is what goes wrong: some numbers don't divide into threes, and no block may hold a single digit.

The old spaces and dashes say nothing about the new blocks. So first we keep only the digits, in order.

Now cut three digits off the front while more than four remain. This is always safe. With five or more digits, taking three leaves at least two behind, and two digits can make a block.

That leaves two, three or four digits. Two or three make one block. Four can't be three and one, so they become two pairs.

The picture below runs this on the fourth example. Watch the row of uncut digits shrink, and see what happens when it reaches four.

<figure data-figure="cut-front"></figure>

### Why four is special

It is tempting to cut threes until three or fewer digits remain. The picture below does that on the same number.

<figure data-figure="lone-digit"></figure>

With four digits left, it takes three and strands the last one. The shortest input that shows it has just four digits: on `"5 3-7-9"` this version returns `537-9`, but the answer is `53-79`.

### Cost

Every cut builds a new string from all the digits after the block. A number with 100 digits copies 97 digits, then 94, and so on, down to 4. That is 1,616 copies to place 100 digits. With `n` characters, the time is O(n²). The digits and blocks take O(n) space.

At 100 characters nobody would notice. But the copying does no useful work, so we can drop it.

## Keep the digits still and move the start

The size of the next block depends only on how many digits are left. We don't need a shorter string to know that. We can remember where the next block starts, and subtract: digits left = all the digits − `start`.

So the digits stay in one string, and `start` moves over them. At each step:

- If four digits are left, take two.
- Otherwise take three, or both digits if only two are left.

Taking two from four leaves two, and the next step takes them as the last block. So the two pairs need no code of their own after the loop.

The picture below runs this on the same number. Watch the count of digits left, which decides the size of each block.

<figure data-figure="move-start"></figure>

This number ends in two pairs. When the count reaches three, as it does at once in `"3-0-4"`, the last block takes all three.

Choosing each block once, without going back to change it, is called a greedy approach. Here the rules fix every block, so there is nothing to go back for.

### Why no digit is left alone

Look at how many digits stay behind after each block. With five or more left, we take three, and at least two stay. With four left, we take two, and two stay. With three or two left, we take them all.

So one digit is never left over. The input has at least two digits, so we don't start with one either.

### Cost

Each character of the input is read once. Each digit is copied into the clean string, into its block, and into the answer. That is a fixed amount of work per digit, so the time is O(n). The digits, the blocks and the answer take O(n) space.
