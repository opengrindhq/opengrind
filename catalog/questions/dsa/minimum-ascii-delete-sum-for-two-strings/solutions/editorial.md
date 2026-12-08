## Keep the most valuable shared sequence

Deleting letters from both strings until they match means keeping a sequence of letters that appears, in the same order, in both strings. Everything else is deleted. Each kept letter stays in both strings, so it is counted twice in the two totals. The cost of the deletions is therefore the total value of both strings, minus twice the value of what is kept.

So the job is to find the most valuable shared sequence, where a letter's value is its character code.

A table over prefixes does this. Let cell (i, j) hold the best value for the first i letters of the first string and the first j letters of the second. If the letters at i and j match, the best value is the cell diagonally above and to the left, plus the value of that letter. If they do not match, the best value is the larger of the cell above and the cell to the left.

Walk through xyz and zy. The totals are 363 and 243, so the sum is 606. The most valuable shared sequence is z alone, worth 122. Keeping y instead is worth only 121, so z wins. Cost: 606 - 2 × 122 = 362.

Only two rows of the table are needed at a time, since each row uses only the one before it.

Time is O(m × n), with up to a million cells here. Space is O(n).
