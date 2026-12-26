## Track two counts per post

With `k` colours there are `k` choices for every post, so `k^n` fences to try. Forty posts and two colours already make over a trillion. We need to count fences without painting each one.

The hard part is the rule. Whether a post may repeat a colour depends on the posts before it, so we can't just multiply by the same number each time.

But look at what the next post needs to know. It can't make three in a row unless the last two posts already match. So one fact about the fence is enough: do its last two posts match, or do they differ?

The picture below has one row for each way to paint two posts with three colours. The boxes on the right are the colours the third post could take. Watch which ones are crossed out.

<figure data-figure="third-post"></figure>

That gives two rules for each new post:

- **Same colour as the post before.** This is allowed only when the last two posts differ. Each of those fences grows into one new fence.
- **A different colour.** This is always allowed. Every fence, of either group, grows into `k - 1` new fences.

So we never need the fences themselves, only how many are in each group. The code calls them `same` and `diff`, and `total` is the two together.

The picture below counts the first example this way, four posts and three colours. Each step fills one box. The arrow shows which older count it came from.

<figure data-figure="grow"></figure>

Building each answer from smaller answers already worked out is called dynamic programming. Here the table shrinks to one column, because each column reads only the one before it.

### Why it's correct

Take the last post off any fence that keeps the rule, and what is left still keeps it. So every fence grows from exactly one shorter fence. Its last post either repeats the colour before it or doesn't, so it is counted once, in one group.

The usual slip is to multiply by `k`, not `k - 1`. That counts the repeated colour again as a "different" one. On three posts and two colours it gives 10, more than the 8 fences that exist. The answer is 6.

Order matters too. `same` takes the old `diff`, so it must be set before `diff` changes. The new `diff` needs the old sum, which `total` still holds.

A fence of one post has no last two posts, so it is answered on its own: `k` ways.

### Cost

The loop runs once for each post from the third on, with one multiplication and one addition. That is O(n) time. It keeps three numbers however long the fence is, so it uses O(1) space.
