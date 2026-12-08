## Count the letters, then compare

Two checks decide the answer.

The first is the letters. A move never gives a word a letter it does not already have. A position swap keeps the letters, and an exchange needs both letters to appear already. So both words must use the same set of letters. If they don't, the answer is false.

The second is the counts. Once the letters match, an exchange can change which letter has which count, but it cannot change the list of counts itself. Position swaps don't change counts at all. So the words are close when their counts, sorted, are equal. Sorting removes the question of which letter owns which count.

Walk through `xyyz` and `zzxy`. Counting gives x 1, y 2, z 1 for the first word and z 2, x 1, y 1 for the second. Both use x, y and z. Sorted, both count lists are 1, 1, 2, so the answer is true.

Complexity: counting the letters takes O(n + m) time, where n and m are the two lengths. The sets and the sorted lists hold at most 26 letters, so that part takes constant time. Space is O(1), because there are only 26 possible letters.
