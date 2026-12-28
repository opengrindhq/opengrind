## Try every substring

Many substrings can hold exactly `k` ones. Zeros at either end make a substring longer without changing its count, so the same ones turn up again and again.

The simplest way is to try them all. Take each start and each end, and count the ones between them. When the count is `k`, compare the substring with the best so far. The shorter one wins. On equal length, the lexicographically smaller one wins.

The picture below runs this on `1001101011` with `k = 3`. Row is the start, column is the end. Watch the green cells gather into blocks.

<figure data-figure="every-substring"></figure>

It is correct, because no substring is skipped. A string of 100 digits has 5,050 substrings, and counting the ones in each reads up to 100 digits. That is O(n³) time. Holding a candidate takes O(n) space.

Each green block is one set of ones with different zeros around it. Only one cell of a block can matter.

## Check each group of k neighbouring ones

Take a beautiful substring that begins or ends with a `0`. Cut that `0` off. The count of ones is the same and the string is shorter, so it was never the shortest.

<figure data-figure="trim"></figure>

So a shortest beautiful substring starts on a `1` and ends on a `1`. It holds `k` ones, with none skipped in between. That leaves one candidate for each group of `k` neighbouring ones: cut from the first one of the group to its last.

List the positions of the ones. If a group starts at index `t` of that list, it ends at index `t + k - 1`. The candidate runs from `ones[t]` to `ones[t + k - 1]`, both included.

The picture below checks each group on the same string. Every candidate is written under the digits it was cut from. Watch the last step, where two candidates have the same length.

<figure data-figure="groups-of-ones"></figure>

Moving a group of fixed size along a list like this is called a sliding window. The window slides over the ones, not over the whole string.

### Why nothing is missed

Every shortest beautiful substring starts and ends on a `1`, so it is one of the candidates. The loop measures all of them. If there are fewer than `k` ones, there is no group, the loop never runs, and the empty string is returned.

The tie needs care. On `s = "110101011"` with `k = 3`, the first and last groups give `1101` and `1011`. Keeping the first one found returns `1101`, but `1011` is smaller. Compare lengths first, and the strings only when the lengths are equal.

The number of groups is the other place to slip. With `m` ones there are `m - k + 1` groups. When `k` equals the number of ones, that is one group, not none.

### Cost

Finding the ones takes one pass. There are at most `n` groups, and cutting out or comparing a candidate copies or reads up to `n` digits. So the time is O(n²), and usually far less. The list of positions and the candidates take O(n) space.
