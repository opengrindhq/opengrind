## Try every way to delete parentheses

One parenthesis too many can often be fixed in more than one way. We need every way, and none that removes more than it must.

The simplest way is to try them all. Each parenthesis is kept or removed, and letters always stay. Build what is left and read it with a count of open `(`. If the count drops below 0, a `)` came with nothing to close. If it ends above 0, some `(` was never closed. Otherwise the string is valid.

Among the valid strings, keep the ones with the fewest removals. The picture below does this for the second example. Watch the first green string set the number to beat, and the second one tie it.

<figure data-figure="every-choice"></figure>

It is correct, because every choice is considered. A set holds the answers, so a string that two choices both leave is returned once.

But each parenthesis doubles the choices. With `p` parentheses there are `2^p`, about a million for 20. Each one can cost a read of the whole string, so the time is O(2^p × n). The set can hold many strings of up to `n` characters, so the space is O(2^p × n) at most.

## Count the extra parentheses, then search

Most of those choices remove the wrong number, or the wrong kind. We can know both before trying anything.

Read the string once, counting the `(` that are waiting to be closed. A `)` closes one of them. If none is waiting, that `)` is extra. At the end, every `(` still waiting is extra too. The picture below counts for the string `())(`.

<figure data-figure="count"></figure>

So every answer removes exactly one `)` and one `(` here. But the count doesn't say which ones. The extra `)` may be the one we stopped at, or one before it.

Now search for the choices. At each parenthesis, two rules decide what is allowed:

- **Remove it** only while one of its kind is still left to remove.
- **Keep a `)`** only when a `(` is open for it to close.

A `(` can always be kept, for now. The picture below runs the search. Watch the crossed-out circles: those choices are refused, and nothing grows under them.

<figure data-figure="search"></figure>

This is backtracking: make a choice, go deeper, then come back and try the other one. All calls share one `kept` list, so a kept character is taken off again on the way back.

### Why it's correct

Fewer removals can't work. Up to the last extra `)`, there are that many more `)` than `(`, so at least that many `)` must go. After it, the same holds for the `(` never closed. Removing exactly the extras does leave a valid string, so these two counts are the fewest.

No answer is missed, because every answer obeys both rules at every step. Nothing wrong gets in either. A kept `)` always had an open `(`, and at the end nothing may be open or left to remove.

One trap is to return only the string the count points at. For `x(y(z)` that gives one string, but there are two: `x(yz)` and `xy(z)`. Another is to skip the set. For `())`, removing either `)` leaves `()`, and it would be returned twice.

### Cost

The count takes one pass. In the worst case the search still branches at every parenthesis, so its time is bounded by O(2^p × n). In practice the two rules cut most branches early: for `())(`, only 4 of the 16 choices are followed to the end.

The search goes `n` calls deep and shares one list, so it needs O(n) extra space, plus the set of answers.
