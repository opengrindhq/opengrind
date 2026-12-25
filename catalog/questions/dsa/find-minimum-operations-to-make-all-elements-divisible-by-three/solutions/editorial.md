## One pass over the remainders

Every number can go up or down, so it looks as if there are many ways to spend the moves. But a move changes only one number. So we can work out each number's fewest moves alone, then add them up.

The simplest way tries both directions. From a number, walk up until you reach a multiple of 3 and count the moves. Then walk down and count again. Keep the shorter walk.

Neither walk is ever longer than two moves, so this is already quick. For `n` numbers it takes O(n) time. Still, it does more work than it needs to.

### No number needs two moves

Multiples of 3 are three apart, so only two numbers fit between one multiple and the next. Each of the two sits right beside a multiple. The picture below shows this for the numbers 0 to 6.

<figure data-figure="one-move-away"></figure>

The remainder after dividing by 3 tells you which case you have:

- **Remainder 0:** the number is already a multiple, so it needs no move.
- **Remainder 1:** the number is just above a multiple, so it needs one move down.
- **Remainder 2:** the number is just below a multiple, so it needs one move up.

So the walks aren't needed. Count the numbers whose remainder isn't 0, and that count is the answer. This is no faster than the walks as the list grows. It is only simpler, with one division for each number.

The next picture runs this on `nums = [5, 9, 8, 6]`. Watch the count: it goes up only when a number turns blue.

<figure data-figure="count-needed"></figure>

### Why it's correct

A number that isn't a multiple of 3 has to change, so it needs at least one move. It also sits beside a multiple, so one move is enough. A move never helps two numbers at once. So no plan can use fewer moves than this count.

The pattern of remainders 0, 1, 2 repeats for ever, so larger numbers work the same way. A 50 has remainder 2 and moves up to 51. At the other end, 1 moves down to 0, which is a multiple of 3 too.

### Two easy mistakes

**Adding the remainder.** The remainder is the number of moves *down* to a multiple. For remainder 2 that is two moves, when one move up would do. The picture below runs this wrong version on the same list.

<figure data-figure="only-down"></figure>

The test `[11, 20]` catches it too. Both numbers have remainder 2, so it returns 4 when the answer is 2. On a list with only remainders 0 and 1 it happens to be right, so test a remainder of 2.

**Counting every number.** A multiple of 3 needs no move. On `[3, 6, 9, 12, 15]` this mistake returns 5, and the answer is 0.

### Cost

The code looks at each of the `n` numbers once and does one division, so it takes O(n) time. It keeps only the count and the current remainder, so it takes O(1) extra space. Every number has to be read, because any one of them could change the answer.
