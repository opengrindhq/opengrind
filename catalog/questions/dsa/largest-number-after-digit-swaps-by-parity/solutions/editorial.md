## Split the digits by parity

Sorting all the digits would give the largest number, but the swap rule forbids it. In 2718 the 7 can never reach the front, because the front digit is even.

The plain way is to build every number the swaps can make, and keep the largest. For 2718 there are only four: the 2 and the 8 in either order, with the 7 and the 1 in either order. The count grows fast, though. Nine digits of the same parity can be lined up in 362,880 ways, which is 9 × 8 × 7 and so on down to 1. Some digits must repeat, since each parity has only five. Even without the repeats, that can be 22,680 different numbers to build for one answer.

Look at what a swap can't change. It trades an even digit for an even one, or an odd digit for an odd one. So each slot, meaning each place in the number, keeps its parity forever. Inside one parity there is no limit: any two digits may trade, as often as we like, so they can end in any order.

That leaves two groups that never mix. Put the even digits in one and the odd digits in the other, and sort each from largest to smallest. Then walk over the slots of `num` from left to right. An even slot takes the next digit of the even group, and an odd slot takes the next one of the odd group.

In the picture below, the bottom rows are the four numbers. Watch each choice cross out rows, so they never have to be built.

<figure data-figure="fill-slots"></figure>

### Why it's correct

Two numbers of the same length are compared at the first slot where they differ. So a larger digit further left beats anything that happens after it. Each slot takes the largest digit its group still has. A smaller one there would lose, whatever came next.

Taking it costs nothing elsewhere. The other group isn't touched, and every slot after this one still gets a digit of its own parity.

Zero is even, so it goes in the even group. In 1003 the 3 and the 1 trade places over the two zeros, which gives 3001. The front slot never ends up with a zero, since it gets at least the digit it started with.

### A wrong idea

Another plan is one pass from left to right, swapping two neighbours when the right one is larger and the parity matches. The picture below runs it on 2468, the test `one-pass-trap`.

<figure data-figure="one-pass"></figure>

One pass moves the 8 only one slot left, so it never reaches the front. There is a second fault. On 2718 this pass changes nothing, because the 2 and the 8 are never neighbours. The rule lets any two digits of the same parity trade, however far apart they are.

### Cost

Let `d` be the number of digits. Sorting the two groups takes O(d log d) time, and the walk visits each slot once. The groups hold every digit, so the extra space is O(d).

The Python and JavaScript code removes the front digit of a group, which shifts the others along. With at most ten digits that is nothing. For a very long number, keep an index into each group, as the C++ and Java code does.
