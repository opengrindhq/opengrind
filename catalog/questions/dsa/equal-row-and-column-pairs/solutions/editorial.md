## Compare every row with every column

There are n rows and n columns, so n × n pairs. For each pair, compare the numbers one by one, and stop at the first difference. Count the pairs that match all the way through.

This is correct. It is O(n³) time in the worst case and O(1) extra space. At n = 200 the worst case is about eight million number comparisons, which is fine at these limits, so a brute force is a reasonable first answer. It stops scaling once n grows, which is why the next approach matters.

## Count the rows, then look up each column

Two lists are equal exactly when their keys are equal. So turn each row into a key, such as a tuple of its numbers, and count how many rows have each key. Then build each column the same way. A column's key appears in the count once for each row that matches it, so adding that count gives the number of pairs with this column.

Take `grid = [[2, 4], [4, 2]]`. The row keys are `(2, 4)` and `(4, 2)`, each seen once. The first column is `(2, 4)`, which is seen once, so it adds 1. The second column is `(4, 2)`, which also adds 1. The total is 2.

Building the keys and looking them up takes O(n²) time, since each row and column has n numbers. The counts take O(n²) space in the worst case, when every row has a different key.
