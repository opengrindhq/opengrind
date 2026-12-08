## Scan for the largest value each move

Each move needs the largest value at that moment. So for each of the k moves, look through the whole list for the largest value, add it to the score, and replace it with its ceiling divided by three. Repeat.

This gives the right answer, because every move takes the best value available. But each move scans all n values, so the whole run costs O(k · n) time, which is about 10¹⁰ steps at the limits. Space is O(1) beyond the copy of the list.

## Keep the values in a max-heap

A max-heap is a structure that holds values and gives back the largest one quickly, in logarithmic time. Put every starting value into it. Then repeat k times: take the largest value, add it to the score, shrink it to its ceiling divided by three, and put the smaller value back.

The reduced value goes back in the same structure, so it can be the largest again later. That is what makes the greedy choice safe: each move takes the best value right now, and the values that come back are considered on equal terms.

On `[4, 1, 11]` with k equal to 3, the heap starts as 11, 4, 1. The first move takes 11 and puts back 4, so the heap holds 4, 4, 1. The second move takes a 4 and puts back 2. The third move takes the other 4. The score is 11 + 4 + 4 = 19.

Building the heap takes O(n). Each of the k moves does one removal and one insertion, each O(log n). Time is O(n + k log n), and space is O(n). The score can reach about 10¹⁴, so it needs a 64-bit type.
