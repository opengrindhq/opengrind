# Sum of All Odd Length Subarrays

A subarray is a run of neighbouring numbers. The list is short, at most 100 numbers, so the simplest correct method is to try every subarray. The faster method asks a different question: how many odd-length subarrays cover each position?

## Add up every odd-length window

Try every start and every end. When the length from start to end is odd, add that window's numbers to the total. This checks every window once, and each window is summed directly.

With n numbers there are about n^2 / 2 windows, and each sum takes up to n steps, so the time is O(n^3). The extra space is constant. At this size it runs comfortably, but it repeats work the windows share.

## Count the windows around each position (optimal)

Look at one position. Let L be the number of positions from the start up to and including it, and R the number from it to the end. A covering window starts somewhere in the first L positions and ends somewhere in the last R. Half of the L times R pairs have an odd length, rounded up. So the position's value is counted (L times R plus 1) divided by 2 times. Multiply the value by that count and add it to the total.

This takes one pass, so the time is O(n). Only a few counters are kept, so the space is O(1).

## Walk through

Take 2, 7, 1. For 2, L is 1 and R is 3, giving (3 + 1) / 2 = 2 windows, so it adds 4. For 7, L is 2 and R is 2, giving (4 + 1) / 2 = 2 windows, so it adds 14. For 1, L is 3 and R is 1, giving 2 windows, so it adds 2. The total is 20.
