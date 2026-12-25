## Write out every row and keep the distinct ones

Laying tiles in every order is easy. The trouble is equal letters: swap two M tiles and the row reads the same, so it must not count twice.

The simplest way is to build everything and let a set drop the repeats. For each length, lay every order of that many tiles. Put each row in the set, then return the set's size.

The picture below does this for `MMT`, one length at a time. Watch the crossed-out boxes: each spells a row that is already there.

<figure data-figure="every-order"></figure>

It is correct, because no order is skipped. With `n` tiles there are up to about e × n! rows, where e is 2.72, and each takes O(n) steps to build. So the time is O(n × n!), and the set takes as much space.

Seven tiles make at most 13,699 orders, so this runs quickly here. But seven tiles that all say A build all 13,699 to find seven rows. We want to stop a repeat before it is built.

## Grow rows one tile at a time

Look at the first place in the row. The first M and the second M both start the same rows. So M needs only one turn there, not one turn for each tile.

That means we don't need separate tiles, only a count of each letter in hand. Start from the empty row. Try each letter with a tile left, and count the row it makes. Then grow that row the same way. Afterwards, put the tile back and try the next letter.

The picture below grows the rows of `MMT` in the same tree. Watch what happens when M is laid while two are in hand: the second M's branch is cut before anything in it is built.

<figure data-figure="one-turn"></figure>

This way of building, undoing and trying the next choice is called backtracking.

### Why each row comes exactly once

Take any row you could make. Its first letter gets a turn at the first place, its second letter at the second, and so on. So the search reaches it.

It can't be reached twice. Two different paths part at some place, where they lay different letters. So their rows differ there.

The empty row is where we start, and it is never counted. The trap is giving a turn to each tile instead of each letter. On `QQR` that counts 15 rows, but the answer is 8.

### Cost

There is one call for each row, plus one for the empty row. Each call looks at up to `n` letters, so the time is O(rows × n). At most `n` + 1 calls are open at once, each holding a row of up to `n` letters. That is O(n²) space.

## Count arrangements for each set of letter counts

We only need how many rows there are, not the rows themselves. So we can count them in groups.

Every row uses some number of each letter. Fix those numbers, say two Ms and one T. Three tiles can be laid in 3! = 3 × 2 × 1 = 6 orders. But the two Ms can swap in 2! = 2 ways without changing the row, so each row was counted twice. That leaves 6 ÷ 2 = 3 rows.

In general, a row of length `L` that uses `c1` of one letter, `c2` of the next and so on has `L! / (c1! × c2! × ...)` different orders. This is the multinomial formula. Add it up over every choice of numbers, except the one that uses no tiles.

The picture below fills one cell for each choice.

<figure data-figure="count-choices"></figure>

Each row uses one exact number of every letter, so it is counted in one cell and no other.

Divide by the factorial of each number, not by the number itself. The two agree for 1 and 2, so the slip hides until a letter is used three times. On `ZZZ` it gives 3! ÷ 3 = 2 rows of length three, but there is only one.

### Cost

A letter with `c` tiles can be used 0 to `c` times, so it has `c + 1` options. The number of choices is all the `c + 1` values multiplied together. For seven different letters that is 2⁷ = 128 choices, in place of 13,699 rows. Each choice takes O(n) work, and only the numbers for one choice are kept: O(n) space.
