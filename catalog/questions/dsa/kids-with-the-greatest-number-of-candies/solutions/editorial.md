## Compare each kid with the largest count

Each kid has to be compared with the whole group. That sounds like many comparisons for every kid.

The simplest way does exactly that. Give one kid the spare candies, then check their total against every count in the list. If no count is larger, mark the kid `true`. For `n` kids that is `n` checks each, so O(n²) time. With at most 100 kids it would pass, but it repeats itself: every kid is checked against the same counts.

Only one of those counts matters. A total that reaches the largest count reaches all the smaller ones too. A total below it loses to the kid who holds it. So find the largest count once, and compare every kid with that single number.

The picture below finds it for `candies = [2, 4, 5, 1, 3]`. Watch the green level: it rises when a taller pile appears, and never comes down.

<figure data-figure="find-largest"></figure>

Now add the 2 spare candies to one kid at a time. The next picture draws them in blue on top of the pile. Watch whether the pile reaches the green level.

<figure data-figure="mark-each"></figure>

Kid 4 ends at exactly 5, level with the tallest pile, and is still marked `true`.

### Why it's correct

Only one kid gets the spare candies, so nobody else's count changes. The largest count is worked out before any candies are given, and it stays right for every kid.

The kid with the largest count is compared with their own old count. That is safe: their total is larger than it, so they are always marked `true`. That matches the rule, since they held the most before getting anything.

### Ways to get it wrong

**Marking a tie false.** Writing `>` in place of `>=` fails on `candies = [1, 4]` with 3 spare. The first kid reaches 4 and ties, so the answer is `[true, true]`.

**Ignoring the spare candies.** Marking only the kids who hold the most now fails on `candies = [4, 3]` with 2 spare. The second kid would reach 5 and pass the first.

**Keeping the candies on the pile.** Each kid is judged alone. If your code writes the new total back into `candies` and finds the largest again, the next kid faces a pile that is too tall. On the example above, kid 4 would be marked `false`, because kid 2 would seem to hold 7.

### Cost

One pass finds the largest count, and a second pass marks the kids. Each does a fixed amount of work per kid, so this is O(n) time. The list of marks takes O(n) space, and beyond it we store only a few numbers.
