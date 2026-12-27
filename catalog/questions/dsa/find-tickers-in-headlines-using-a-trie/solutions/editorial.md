## Check every name at every start

A name can begin anywhere in the headline, and it can sit inside another name. So we can't split the headline into words and look each one up.

The simplest way is to slide each name along the headline. At each start, compare letters from the left until one differs or the name ends. If the whole name matches, collect its ticker and take the next name.

The picture below does this for the headline `IONIC`. The grid has a row for each name and a column for each start. Watch the second step: checking `IONIC` reads `ION` all over again.

<figure data-figure="every-start"></figure>

This is correct, because every name is tried at every start until it is found. But 10,000 names and 100,000 starts make a billion pairs. With `C` names, a headline of length `L` and a longest name of `k` characters, that is O(C × L × k) time. The tickers found take O(C) space.

## Walk the names from each headline position

Names that begin alike read the same characters of the headline. If we store those shared characters once, reading them once checks all of those names.

So put the names into a tree with one character on each node. A name starts at the empty top and moves down one character at a time. A node is added only where one is missing. This tree is called a trie, or prefix tree.

A name can end partway down a longer one, so the node where each name ends must be marked. In the picture below, watch what `IONIC` adds after `ION`.

<figure data-figure="build"></figure>

Now stand at one start in the headline and move down the tree with each character. The path spells what the headline holds from there. Every name that matches at this start ends somewhere on that one path.

Collect tickers at every name end you pass, and keep going. Stop when no node carries the next character, or when the headline runs out. Then go back to the top for the next start.

The picture below runs this on the same headline. The grid has the same rows and columns, but now one walk settles a whole column.

<figure data-figure="walk"></figure>

### Why it's correct

If a name appears at start `i`, the walk from `i` can follow all its characters, so it passes that name's end. If a walk passes a name's end, the headline has just spelled that name. Every start gets a walk, so nothing is missed and nothing false is added.

Three mistakes break this:

- **Stopping at the first name found.** With `Dot` and `Dotcom Labs`, the headline `Dotcom Labs` would return only Dot's ticker. The walk must go on past `Dot`.
- **Starting the next walk where the last one ended.** With `ABA` and `BAB`, the headline `ABABA` would return only the ticker of `ABA`, because `BAB` begins inside the first match.
- **Keeping the tickers in a list.** `Acme` and `Acme Foods` share the ticker `ACM`, which would then come back twice. A set keeps it once.

### Cost

Let `S` be the total length of the names. Each of their characters is one step when the tree is built. A walk is at most `k` steps, because no path is longer than the longest name. That is O(L × k + S) time. With names of at most 20 characters, 100,000 starts take at most about 2 million steps. Sorting the `F` tickers found adds O(F log F).

One more detail keeps this bound. Many companies can share a name, so one node can hold hundreds of tickers. The code remembers which name ends it has collected, and copies each one's tickers only the first time.

The tree has at most one node for each character of the names, so it takes O(S) space.
