## Count the matches over each character

Finding the words is easy. The hard part is where the tags go when two matches meet.

The simplest idea is to wrap each match in its own tags. That breaks on the first example, `s = "xaby"` with the words `ab` and `by`. Both matches need the `b`, and the answer must show one part, not two.

So settle the covered characters first and the tags second. A character is covered if at least one match lies over it. The most direct way is to visit every character of every match and note it as covered. Say `s` has `n` characters, and there are `W` words of at most `L` letters. Each try compares up to `L` letters, and each match then writes up to `L` marks. That is O(n × W × L) time.

There is a tidier way to note a match. Between its start and its end, nothing changes. So keep a row of boxes called `change`, one for each position and one extra. For each match, add 1 to the box where it starts, and take 1 from the box just past its end.

Two boxes for each match save writing up to `L` marks. The total time does not change, because comparing the letters already costs that much.

The picture below does this for the first example. Watch what a miss writes: nothing. The word still goes on to the next position, because it may match more than once.

<figure data-figure="record"></figure>

Now read the boxes from the left and add each one to a count. The count is the number of matches that have started and not yet ended. Where it is above 0, the character is covered. A word listed twice adds 2 where it matches and takes 2 at the end, so the count still says how many matches are open. Watch `b`, where two matches overlap.

<figure data-figure="total"></figure>

A row of changes like this is called a difference array. The count that adds them up is a prefix sum, the sum of every box so far.

The tags are now simple. A part starts at a covered character with no covered character before it. It ends at a covered character with none after it.

<figure data-figure="tags"></figure>

### Why the parts come out right

A match adds 1 where it starts and takes it back just past its end. So it counts for exactly the characters it covers. The count is above 0 when some match covers the character, and 0 when none does.

Tags are written only at the edges of a covered part. Two matches that overlap or touch leave no uncovered character between them, so there is no edge there. A word longer than `s` fits at no position, and an empty list has no word to try. Both give nothing to mark, so every count is 0 and the string comes back unchanged.

### When two matches only touch

A tempting version sorts the matches and joins two of them when they overlap. The picture below runs it on `s = "pqrs"` with the words `pq`, `rs` and `x`.

<figure data-figure="kept-apart"></figure>

Touching is not overlapping, so it writes two pairs of tags. Now add up the changes for the same string. Watch position 2, where one match has just ended and the next one starts.

<figure data-figure="touching"></figure>

The count goes from 1 to 1. It never reaches 0, so the part never breaks.

### Cost

Each of the `W` words is tried at up to `n` positions, and each try compares up to `L` letters. That is O(n × W × L) time, about a million letter comparisons at the limits. The count and the tags are one pass each.

The boxes, the covered characters and the answer each grow with `n`, so the space is O(n).
