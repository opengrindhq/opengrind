## Copy the digits, then double from the back

Doubling on paper starts at the ones digit. Here the ones digit is the last node, and the links lead only forward.

Reading the whole list as one integer looks like a way round it. But the list may have 10,000 digits, and a 64-bit integer holds about 19. So we double digit by digit.

A node holds one digit, and a doubled digit can reach 10 or more. The ten moves one place to the left, as a **carry** of 1. So a digit can't be finished until we know the carry from its right.

The simplest fix is a copy. Walk the list once and put its digits into an array, which we can read from either end. Then read the array from the back.

For each digit, work out `total = 2 × digit + carry`. The ones digit of `total` goes into a new node in front of the answer. The tens digit of `total` is the next `carry`.

The picture below doubles 746. Watch the last step: every digit is done, but a carry is left.

<figure data-figure="copy-then-double"></figure>

Each digit is read twice, once in each walk, so the time is O(n). The array holds n digits, so the space is O(n).

## Reverse, double, reverse

We needed the copy only because the links lead away from the ones digit. Links can be changed. Turn each one round, and the list itself starts at the ones digit.

<figure data-figure="which-way"></figure>

Turning a list round is one walk. At each node, save the next node, point the link back at the node before, and step on.

Now walk from the ones digit. Double each node in place and pass the carry along the link. If a carry is left at the end, link a new node after the last one. Then turn all the links back, and that node comes first.

The picture below runs this on 746 again. Now the arrows for the carry lead the same way as the links.

<figure data-figure="turned-walk"></figure>

### Why it is right

When we reach a node, every digit to its right in the number is finished. So its carry is known, and the digit we write is final.

The carry is never more than 1. The largest total is 9 + 9 + 1 = 19.

### The traps

Drop the carry left at the end, and `single-five` fails: 5 doubles to 0 when the answer is 10.

Double each digit alone, and `four-six` fails: 46 becomes 82 when the answer is 92.

Forget to turn the links back, and `four-six` fails too: the list reads 29.

### The cost

There are three walks of the list, one to turn it, one to double and one to turn it back. That is O(n) time. We keep a few variables and add at most one node, so the extra space is O(1).

The price is that the input list is changed. If the caller still needs it, use the first approach.

One walk is enough if you look one node ahead. The carry into a digit is 1 exactly when the digit after it is 5 or more. From 5 up, doubling alone reaches 10. At 4 or less, even a carry only makes 9.
