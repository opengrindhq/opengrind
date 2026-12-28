## Pattern

Counts in place of a list: one pass for the sums, and a walk with a running total to find a place in sorted order.

## Key insight

In the sorted sample, each value holds one run of places as long as its count. Adding up the counts tells you where each run ends, so you can find the value at any place without writing the sample out.

## Questions that lead there

1. Show `question`. How many numbers does this sample hold, and what are they?
2. How would you get all five statistics with no cleverness at all? Show `write-out`, then step through it.
3. The sample can hold a billion numbers. What happens to that list?
4. Which of the five can you read straight from the counts, with no list?
5. Three copies of 20 are in the sample. What do they add to the sum, and what do they add to the size? Show `add-up`, then step through it.
6. In the sorted sample, where do all the copies of 40 sit? How many numbers come before them?
7. So how could you tell which value sits at place 4? Show `places`, then step through the first search.
8. After 10 and 20 you have passed 4 numbers. Is place 4 one of them? Step through the second search.
9. This sample has 8 numbers. Which places are central, and what do you do with the two values?
10. Now take another sample, of six numbers. Show `one-middle`, step through it, and ask what went wrong.
11. Does any step take longer when every count is a million times larger?

## Traps

- **Taking one central place when the size is even.** Ask: "Six numbers. How many are to the left of the one you picked, and how many to the right?" Let them run `even-middle-differs`: it returns 8 instead of 5.5.
- **Stopping when the total equals the place.** Places start at 0, so a total of 3 has passed places 0, 1 and 2, not place 3. Let them run `example-1`: the median comes out as 5 instead of 7.
- **Adding the count to the sum, not the value times the count.** The mean then comes out as 1 for every sample. Let them run `example-1`.
- **Dividing by the number of different values.** The mean is over every number in the sample. Let them run `example-1`: it gives 13 instead of 6.5.
- **Returning the largest count as the mode.** The mode is the value that has that count. Let them run `example-1`: it returns 3 instead of 9.
- **Holding the sum in a 32-bit integer.** Ask how large the sum of a billion numbers can be. In C++ or Java, let them run `huge-single-value`.

## Prerequisites

- Arrays and a single pass over them.
- What the mean, the median and the mode of a list are.
