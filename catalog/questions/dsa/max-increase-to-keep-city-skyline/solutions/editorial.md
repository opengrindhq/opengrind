## Scan the row and column for each building

For each building, find the tallest in its row and the tallest in its column. It may grow to the smaller of the two. Add that growth to the total. This is correct: a building that grows no higher than its row's and column's tallest cannot change the outline from any side.

The cost is O(n^3) time for an n by n city, since each of the n^2 buildings scans a row and a column of length n. At the limit of fifty by fifty that is about 250,000 steps, so it runs fast enough. It repeats the same scans, though, and the next approach avoids that.

## Find each row's and column's tallest, then cap each building

Make two passes first. One finds the tallest building in every row. The other finds the tallest in every column. Then each building may grow to the smaller of its row's tallest and its column's tallest. Add up those growths. The work is O(n^2) time and O(n) space.

Take the first example, a 3 by 3 city:

```
2 0 3
1 4 0
0 5 1
```

The tallest in the rows are 3, 4 and 5. The tallest in the columns are 2, 5 and 3. The caps are the smaller of the two for each building:

```
2 3 3
2 4 3
2 5 3
```

Subtract each building's height from its cap: 0, 3, 0 / 1, 0, 3 / 2, 0, 2. The total is 11.

Avoid the two shortcuts. Using the row's tallest alone ignores the view from the north. Using the tallest in the whole city lets a tower in one corner raise buildings that sit in other rows and columns.
