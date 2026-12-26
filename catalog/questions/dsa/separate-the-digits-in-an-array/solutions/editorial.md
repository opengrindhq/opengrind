## Walk each number's digits in order

Going through the list is easy. The hard part is inside each number: 506 is one value, and we need its 5, its 0 and its 6, in that order.

Every digit has to be written, so no method can take fewer steps than there are digits. The plain way already meets that limit, so there is no faster trick to find. What's left is to get the order right.

**A number written as text already has its digits side by side, from left to right.** So nothing has to be cut apart. Turn the number into text and read it one character at a time. Turn each character back into a digit, and add it to the end of the answer.

The picture below does this for the first example. Watch the bottom row: each digit goes straight after the one before it.

<figure data-figure="digit-by-digit"></figure>

### Why it's correct

The outer loop takes the numbers in order, and the inner loop takes one number's digits from left to right. We only ever add at the end of the answer. So the answer holds the digits in exactly the order we read them.

Each digit is read once, so none is lost and none is written twice. A 0 is a character like any other. A number with one digit goes through the inner loop once, and equal numbers are each written in full.

### The digits come out backwards

You can also get the digits with arithmetic. Divide by 10: the remainder is the last digit, and the quotient is what is left. But the last digit comes out first. The next picture runs that idea on `[14, 9]`.

<figure data-figure="right-to-left"></figure>

To repair it, collect the digits of one number in a short list, reverse that list, and then add it to the answer. Don't reverse the whole answer at the end. That turns the order of the numbers around too, and `[14, 9]` gives 9, 1, 4.

### One cut is not enough

Another tempting idea is to cut each number into its tens and its units. It works for every number up to 99. The next picture tries it on longer ones.

<figure data-figure="two-parts"></figure>

The tens of 101 are 10, which is two digits and not one. A number here can have up to six digits, so the code needs a loop and not a single cut.

### Cost

Let D be the number of digits in the whole list. Each digit is read once and written once, so the time is O(D). A number up to 100,000 has at most six digits, so 1,000 numbers give at most 6,000 steps.

The answer holds D digits, so it takes O(D) space. Apart from the answer itself, we keep only the text of one number, at most six characters.
