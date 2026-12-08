## Build the answer from a table of shared runs

Shorter answers come from sharing letters. A letter that both words use at the same point can be written once. So the question is how much the two words can share, and in which order.

Make a table `shared[i][j]`. It holds the longest run that the tail `str1[i:]` and the tail `str2[j:]` can share in order. Fill it from the ends of the words inward. If the letters at `i` and `j` match, one letter is shared, so `shared[i][j] = shared[i+1][j+1] + 1`. If they don't, the best run either drops the letter of `str1` or the letter of `str2`, so take the larger of `shared[i+1][j]` and `shared[i][j+1]`.

Then walk both words from the front. When the letters match, write one and move on in both. When they don't, look at the table and write the letter from the word whose skipped side keeps the longer shared run, and move on in that word. Finish by adding whatever is left of each word.

On the first example, `str1 = "ab"` and `str2 = "ba"`, the table gives `shared[0][0] = 1`. At the start the letters are `a` and `b`. Skipping `str1` keeps `shared[1][0] = 1`, which is not less than `shared[0][1] = 1`, so write `a` and move on in `str1`. Then `b` matches `b`, so write `b` once. The last `a` of `str2` is left, so the answer is `aba`, which has length 3.

The table has (n + 1) * (m + 1) cells, each filled in constant time, so this is O(n * m) time and space. At 1000 letters each, that is about a million cells.
