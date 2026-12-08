# Paint House

## Three running totals

Go along the row and keep three numbers: the least total so far if the current house is red, the least if it is blue, and the least if it is green. For the next house, painting it red means it must not match the house before, so the house before must have been blue or green. Its red total is therefore the house's red cost plus the smaller of the previous blue and green totals. Blue and green work the same way.

Take the rows 3, 1, 4 and 2, 6, 5 and 7, 2, 8. After the first house the totals are 3, 1 and 4. For the second house, red costs 2 + min(1, 4) = 3, blue costs 6 + min(3, 4) = 9, and green costs 5 + min(3, 1) = 6. For the third house, red costs 7 + min(9, 6) = 13, blue costs 2 + min(3, 6) = 5, and green costs 8 + min(3, 9) = 11. The least of the last three totals is 5.

The loop reads each row once, so the time is O(n) for n houses. Only the previous three totals are kept, so the extra space is O(1). Every house's cost is added exactly once, so the final answer is the cheapest complete painting.
