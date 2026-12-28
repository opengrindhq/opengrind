## Try every bag size as the target

All the kept bags must end up with the same number of beans. Call that number the target. The hard part is that nobody tells us which target is best. A low target trims every big bag. A high target empties every small one.

Once we pick a target, the work is forced. A bag with fewer beans can't be filled up, so it must be emptied. A bag with more is trimmed down to the target.

Only sizes that some bag already has are worth trying. Take bags of 4, 7, 1, 6 and 4, and a target of 5. It keeps the bags of 6 and 7, with 5 beans each. Raise the target to 6, and the same two bags stay with one more bean each. So a target between two sizes always loses to the next size up.

The picture below tries each size. Watch how the orange beans, the ones taken out, move from big bags to small ones.

<figure data-figure="every-target"></figure>

This is correct, but each target looks at every bag again. With 100,000 different sizes, that is 10 billion looks. The time is O(n²). The set of targets takes O(n) space.

## Sort, then sweep through each bag as the target

Look at the beans that stay instead of the ones that come out. Every kept bag holds exactly the target. So the beans that stay are the number of kept bags times the target, with no adding up.

We only need to know how many bags are kept. Sort the bags from smallest to largest, and that count is free. When bag `i` is the target, it and every bag after it are big enough. That makes `n - i` bags.

The picture below shows the same bags in size order. Watch the green beans: they always form a solid block. The step's cost is the total minus that block.

<figure data-figure="kept-block"></figure>

The biggest block is 4 bags of 4, which keeps 16 of the 22 beans. So 6 come out.

### Why it's correct

Every size gets its turn as the target, and no other target can do better. The total never changes, so keeping the most beans is the same as taking out the fewest.

Equal bags need one check. The second bag of 4 counts the first one as emptied, so its cost is too high for that target. That can't spoil the answer, because the first bag of 4 has already given the right cost.

Three near-misses fail:

- **Cutting every bag to the smallest size** never empties a bag. On bags of 3, 8, 8 and 1 it takes out 16 beans. Emptying the 3 and the 1 takes only 4.
- **Keeping only the largest size** never trims a bag. On bags of 7, 3 and 3 it takes out 6. Trimming the 7 down to 3 takes only 4.
- **Skipping the sort** breaks the count, because later bags may be too small. On bags of 9, 7, 5, 3 and 1, the first step claims to keep 5 × 9 = 45 beans out of 25.

### Cost

Sorting takes O(n log n) time, and the one pass after it is O(n). The sorted copy takes O(n) space.

The total can reach 10 billion beans. In C++ and Java, the total, the block and the answer need 64-bit integers.
