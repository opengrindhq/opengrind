## Sort, then take from each end

Sort the costs first. Then two separate passes give the two answers.

Minimum: buy the cheapest candy left. The candies it takes free are the most expensive ones left, so k of them come off the top. Repeat until nothing is left. A purchase that runs short takes whatever remains, so the loop simply ends.

Maximum: buy the most expensive candy left. Its free candies are the cheapest ones, so k of them come off the bottom. Repeat the same way.

Why it works: each purchase's paid candy is what moves the total. For the minimum, paying the cheapest and giving away the priciest is the best trade at every step. For the maximum, it is the reverse. Swapping a paid candy for a different one never helps, so the end-based choice is the best one.

Walk through example 1, costs 5, 1, 4 with k = 1. Sorted, they are 1, 4, 5.

Minimum: buy 1 and take 5 free. One candy is left, 4, so buy it. Total 1 + 4 = 5.

Maximum: buy 5 and take 1 free. One candy is left, 4, so buy it. Total 5 + 4 = 9.

Complexity: sorting takes O(n log n) time. The two passes take O(n) time. The sorted copy takes O(n) space.
