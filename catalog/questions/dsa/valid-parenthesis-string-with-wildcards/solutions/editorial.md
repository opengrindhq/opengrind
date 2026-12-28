## Try every fill

Each `X` can be any of six brackets, and one wrong choice spoils the whole string. Looking at an `X` alone, you can't tell which bracket it should be.

The simplest way is to try them all. Fill in every `X`, then check the result with a stack, a pile where you only touch the top. An opening bracket goes on the pile. A closing bracket must match the kind on top.

The picture below does this for `{XX})}`. The grid holds every way to fill its two wildcards. Watch why each fill is crossed out.

<figure data-figure="every-fill"></figure>

This is correct, because no fill is skipped. But every extra `X` multiplies the work by six. With `k` wildcards and `n` characters it takes O(6^k × n) time and O(n) space. Twenty wildcards have over 3,000 trillion fills.

## Pair the first bracket

Most fills fail for the same few reasons. So stop asking what each `X` is, and ask who its partner is.

The first character has to open a bracket, and something later has to close it. Guess where that partner is. The picture below makes one guess and shows what it leaves.

<figure data-figure="one-partner"></figure>

Pairs never cross. So once the partner is fixed, the part inside the pair and the part after it have nothing to do with each other. Each must balance on its own, and each is the same question on a shorter string.

Two characters can be partners when some choice makes them an opening and a closing bracket of one kind. An `X` can play either side. Every `X` ends up in exactly one pair, so its choice never affects another pair.

An empty part is balanced. A part of odd length never is, so only every second position is worth trying as a partner.

The same part comes up under different guesses. So write down each answer the first time, in a table with one cell for each start and end. The picture below runs this on the same string. Watch the orange cell: twice it was filled earlier and is only read. A cell that stays empty was never asked for.

<figure data-figure="remembered"></figure>

A smaller question that is solved once and then looked up is the idea behind dynamic programming. Because each question here is a stretch of the string, this form is called interval DP.

### Why nothing is missed

In any valid fill, the first bracket has one partner. We try every position it could be, so we try that one too. The two parts it leaves are valid in that fill, so their cells say true. In the other direction, two balanced parts and a matching pair always join into a balanced string.

### Why counting isn't enough

With one kind of bracket and an even length, you could track only the fewest and the most brackets that can be open. With three kinds that breaks. The picture below runs it on `(]XX`.

<figure data-figure="kinds-ignored"></figure>

The count says true, but the answer is false. The partner method compares the two characters of every pair, so it can't make this mistake.

### Cost

There are about n² / 2 parts, and each tries at most n / 2 partners. That is O(n³) time. The table takes O(n²) space. For 20 characters, that is a few hundred small steps in place of trillions of fills.
