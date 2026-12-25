## Copy the list twice

Nothing is hard to compute here. The work is saying exactly where each value goes.

The simplest way takes two loops. The first copies `nums` into the new list. The second goes over `nums` again and adds the same values after the first block. That is already O(n) time, so there is no slow version to beat.

One loop can do both. The first block has `n` values, so the second block starts at position `n`. A value at position `i` of the first block is therefore at position `i + n` of the second. **Each value has two places, `n` apart, and both are known the moment we read it.**

So make a list of `2n` places. For each `i`, work out `j = i + n`, then write `nums[i]` to `ans[i]` and `ans[j]`.

The picture below runs this on `[7, 2, 7, 5]`. Watch the two arrows: they start at the same value, and always land 4 places apart.

<figure data-figure="copy-twice"></figure>

### Why it's correct

As `i` goes from 0 to `n - 1`, the first write covers positions 0 to `n - 1`. The second covers positions `n` to `2n - 1`. Together they fill every place once, and no write lands on another. Both blocks are filled from left to right, so both keep the order of `nums`.

### Two ways to go wrong

- **Writing the second block backwards.** On `[3, 2, 1]` that gives `[3, 2, 1, 1, 2, 3]`. The answer is `[3, 2, 1, 3, 2, 1]`.
- **Dropping repeated values.** On `[5, 9, 5, 9, 5]` that gives only `[5, 9, 5, 9]`. The answer has 10 values, because each block keeps every repeat.

Also, don't add the second block onto `nums` itself. The question asks for a new list, with `nums` left as it was.

### Cost

The loop runs `n` times and writes two values each time, so it takes O(n) time. The answer has `2n` places, so it takes O(n) space. Any solution must write those `2n` values, so none can take less than O(n) time.

Most languages have a built-in way to join two lists, such as `nums + nums` in Python. It does the same copying at the same cost. In an interview, say that, then write the loop if asked.
