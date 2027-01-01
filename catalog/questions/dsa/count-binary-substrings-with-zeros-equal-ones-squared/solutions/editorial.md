## Check every substring

A substring that fits can start anywhere and have many different lengths. We don't know which ones to look at.

The simplest way is to look at all of them. Fix a start, then move the end one character at a time and keep count of the ones. Every other character in the substring is a zero. So we know both counts at every step, and can compare the zeros with `ones × ones`.

The picture below does this on the first example, `1001`. Each step writes one substring's length in its cell of the grid, and turns it green when it fits. Watch the whole string: its 2 ones need 4 zeros, and it only has 2.

<figure data-figure="every-substring"></figure>

This is correct, because no substring is skipped. But a string of 20,000 characters has about 200 million substrings. That is O(n²) time and O(1) space, which is too slow. Most of those checks could never succeed, and we can tell before making them.

## Fix the number of ones

Call the number of ones `k`. The substring then needs exactly `k × k` zeros. Its length can only be `k + k × k`.

So choosing the ones settles the length. The picture below shows the first three choices.

<figure data-figure="settled-length"></figure>

Now the work is small. For each `k`, slide a window of that one length along the string. Count the windows that hold exactly `k` ones. Their other characters must be the `k × k` zeros, so there is no need to count zeros at all.

### Counting the ones in a window

Counting a window one character at a time would be slow. Instead, count once from the left. Let `prefix[p]` be the number of ones before position `p`. Totals kept like this are called **prefix sums**.

<figure data-figure="running-ones"></figure>

A window from `start` up to, but not including, `end` holds `prefix[end] - prefix[start]` ones. That takes the ones before the window off the ones before its end.

### The whole walk

The picture below runs this on `110000`. Watch the grid, where each cell holds a substring's length. Only the cells of length 2 and 6 are ever checked: 6 of the 21.

<figure data-figure="windows"></figure>

### Why nothing is missed

Every substring that fits has some number of ones, `k`. It can't be 0, because that would need 0 zeros too, and the substring would be empty. So it has exactly the length we try for that `k`, and we check every window of that length. A substring has only one count of ones, so it is never counted twice.

The easy slip is at the end of the string. The last window starts at `n - length`, and that start must be included. On `000000000111`, leaving it out finds 2 substrings instead of 3, because the whole string is never checked.

### Cost

The length `k + k × k` must fit in the string, so `k` stays below the square root of `n`. For 20,000 characters, `k` stops at 140. Each `k` slides over at most `n` starts, and each window is one subtraction. That is O(n √n) time: under 2 million windows here, instead of 200 million substrings. The prefix sums take O(n) space.
