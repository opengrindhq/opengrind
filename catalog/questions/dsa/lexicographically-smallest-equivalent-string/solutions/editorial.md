## Search outward from each letter

Each position of `base_str` can be made small on its own. So the question is only this: what is the smallest letter each letter can turn into? The hard part is that no pair may name both of them.

It is tempting to keep, for each letter, the smallest letter it is paired with. The picture below tries that on the fourth example. Watch `e` at the last step: it stops at `c`, although `c` itself can become `b`.

<figure data-figure="direct"></figure>

Equivalence carries on through a chain, so we must follow the whole chain. Think of each letter as a point and each pair as a line. Two letters are equivalent exactly when lines lead from one to the other. So from each letter, search everything it can reach, and keep the smallest letter found.

<figure data-figure="walk"></figure>

This is correct, because a search misses nothing its lines lead to. But look at the repeats. The searches from `b`, `c`, `d` and `e` walk the same four letters and find the same answer.

Building the lines takes O(n) for `n` pairs. Each of the 26 searches may walk every line, and writing the answer takes O(m) for a base string of length `m`. That is O(26 × (26 + n) + m) time. The lines take O(26 + n) space.

With 26 letters that is fast enough. With `k` different symbols it would be `k` searches, each over every line.

## Union-find with the smaller letter as root

All letters of a group share one answer, so the group should be found once. **If each group is named by its smallest letter, looking up a letter's group gives the answer directly.**

Give every letter a parent, at first itself. Follow parents until a letter is its own parent. That letter is the root, and it names the group. This structure is called union-find.

For each pair, find both roots, `ra` and `rb`. Point the larger root at the smaller one. The picture below runs this on the same example. Watch the third pair: neither `c` nor `e` is a root, and one new arrow still joins their two groups.

<figure data-figure="join"></figure>

### Why it is right

At the start every letter is alone, so each root is the smallest in its group. A join keeps the smaller of two roots, and each was the smallest of its own group. So the kept root is the smallest of the joined group.

After the last pair, two letters share a root exactly when a chain of pairs links them. So a letter's root is the smallest letter it can become. Every position gets its smallest letter, which makes the whole string smallest.

### Three near misses

- **Letting the first letter of a pair win.** On `root-trap`, `s1 = "b"` and `s2 = "a"`. The group would be named `b`, and `"ab"` would become `"bb"`, not `"aa"`.
- **Linking the letters themselves, not their roots.** On `overwrite-link`, `c` is paired with `b`, then with `a`. The second link replaces the first, so `b` is cut off and stays `b`.
- **Rewriting `base_str` pair by pair, with no groups.** On `chain-trap`, the pairs are `c, d` and `d, a`, and the base is `"cad"`. Swapping the larger letter for the smaller at each pair gives `"cac"`, not `"aaa"`.

### Cost

Each pair takes two walks to a root, and each letter of `base_str` takes one. A walk passes at most 25 links, because there are 26 letters. So the time is O(n + m). The parents take O(26) space, besides the answer.

On the way up, the code points letters at their grandparents, so later walks are shorter. This is called path halving. It matters more when there are many symbols in place of 26 letters.
