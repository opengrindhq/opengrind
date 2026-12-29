## Try every triple

The three buildings of a good pick can stand anywhere along the street. Looking at neighbours isn't enough.

The simplest way is to try every pick. Choose a first building, then a middle of the other type, then a last building of the first type again. Count each one that works.

The picture below does this on `1001`, one first building at a time. Watch the list of picks: the ones that don't alternate are crossed out.

<figure data-figure="every-pick"></figure>

This is correct, because no pick is skipped. But the number of picks grows fast. Four buildings make 4 picks, and 100,000 buildings make about 167 trillion.

That is O(n³) time, which is far too slow. It uses O(1) space.

## Count around each middle building

Every good pick has one building in the middle, and its type decides the other two. A middle `1` needs a `0` on each side. A middle `0` needs a `1` on each side.

The picture below keeps building 2 of `001010` in the middle. Then it pairs every building before it with every building after it.

<figure data-figure="one-middle"></figure>

Each end only has to differ from the middle. So the choice before never limits the choice after, and we can multiply. Two zeros before times two zeros after makes 4 good picks. We don't need to list them:

`picks = other type before × other type after`

Both counts are cheap. Count the zeros and ones in the whole street once. Then walk from left to right and keep how many of each you have passed. The ones still ahead are the total minus the ones passed. A count kept for everything so far is called a prefix count.

The picture below gives each building a turn in the middle. Watch the two counts, and the row that keeps what each turn added.

<figure data-figure="each-middle"></figure>

The turns make 0, 0, 4, 1, 3 and 0 picks, so the answer is 8.

### Why it's correct

A good pick has exactly one middle building. So it is counted in that building's turn and in no other. Within a turn, each pair of a building before and a building after is a different pick.

The common mistake is to count zeros around every middle. With a `0` in the middle, that counts `000`, which doesn't alternate. On `10101` it returns 1, and the answer is 5.

Another is to multiply by the total instead of the count still ahead. On `1000001` that returns 35, and the answer is 5.

### Cost

One pass counts the zeros, and one pass walks the street with constant work at each building. That is O(n) time. Only a few counts are stored, so it is O(1) space.

The answer itself can reach the tens of trillions. In C++ and Java, keep it in a 64-bit integer.
