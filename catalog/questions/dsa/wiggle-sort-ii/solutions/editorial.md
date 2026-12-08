## Sort with a bubble sort, then deal the halves out

Sort the array with a plain bubble sort, which swaps neighbours until the array is in order. Then split the sorted values into a smaller half and a larger half, and deal them into the even and odd positions, each read from its largest value down. The bubble sort takes O(n²) time and O(n) space for the copy.

## Sort a copy, then deal the halves out in reverse (optimal)

Sort a copy of the values. Let the smaller half be the first ceil(n / 2) values and the larger half the rest. Fill the even positions from the largest value of the smaller half down, and the odd positions from the largest value of the larger half down. The copy is sorted once, so the time is O(n log n). The space is O(n) for the copy.

Reading each half from its largest value down matters when values repeat. Copies of the middle value that fall in the smaller half go to the first even positions, and copies that fall in the larger half go to the last odd positions. They end up at opposite ends of the array, so they never sit side by side. Because the input is guaranteed to have an answer, this layout is always a valid zigzag.

## Walk through example 1

Take `[3, 1, 2]`. The sorted copy is `[1, 2, 3]`, and the smaller half has two values, 1 and 2. The even positions get 2 and then 1, and the odd position gets 3. The result is `[2, 3, 1]`, which zigzags as 2 < 3 > 1.
