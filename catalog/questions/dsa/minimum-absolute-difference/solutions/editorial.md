## Compare every pair

Look at every pair of values. Work out the gap for each pair, and find the smallest. Then collect each pair whose gap equals it, with the smaller value first, and sort the list.

This is correct at any size. But a list of 100,000 values has about five billion pairs, and that is too many to check within the time limit. Use it to see the problem, then move on.

## Sort, then compare neighbours

Sort the values first. Once they are in order, the closest pair is always two values that sit next to each other. If a third value lay between two values, the gap between them would be split in two, and each part would be smaller than the whole gap. So a pair that is not next to each other can never be the closest.

Walk the sorted list once and find the smallest gap between neighbours. Then list each neighbouring pair that has that gap. Because the list is sorted, the pairs come out in ascending order without any extra work.

Take `[8, 5, 1, 12]`. In sorted order the values are 1, 5, 8, 12. The gaps between neighbours are 4, 3 and 4. The smallest is 3, which belongs to the pair 5 and 8. The answer is `[[5, 8]]`.

The sort takes O(n log n) time. The neighbour walk takes O(n). The space is O(n) for the sorted copy and the answer.
