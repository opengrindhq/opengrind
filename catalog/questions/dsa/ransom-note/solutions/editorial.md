## Find and remove

It is easy to see that a letter is in the magazine. It is harder to know whether an earlier part of the note already used it.

So do what you would do with scissors. Treat the magazine as a pile of letters, and take one out each time the note uses it.

1. Put every magazine letter in a pile called `available`.
2. For each letter of the note, look along the pile for a match.
3. If there is one, take it out. If there is none, return false.
4. If the whole note is covered, return true.

The picture below runs this on the fourth example, note `sells` and magazine `lesson`. Watch the l. The first one finds a match, and the second one finds none.

<figure data-figure="remove"></figure>

It is correct, because a letter taken out can't be used again. The search is the slow part. For a note of `n` letters and a magazine of `m`, each letter may look along the whole pile. That is O(n × m) time. The pile is a copy of the magazine, so it takes O(m) space.

## Count the magazine letters

The search looks for one particular box in the pile. But one l is as good as another. We never need to know where a letter is, only how many are left.

So keep a count for each letter instead of the pile.

1. Read the magazine, and add one to the count of each letter you meet.
2. Read the note. If a letter's count is zero, return false.
3. Otherwise take one off that count and go on.
4. If the note ends, return true.

The picture below runs this on the same two words. Watch the count for l go up to one, down to zero, and then stop the note.

<figure data-figure="counts"></figure>

When the note does work, it is read to the end. The next picture shows the third example, note `zz` and magazine `zzyz`. Some letters are left over, and that is fine.

<figure data-figure="covered"></figure>

### Why it is correct

At every moment, a letter's count is how many copies the note has not used. A count above zero means there is a copy to take. A count of zero means every copy is spent, or there never was one. No later letter can bring a copy back, so stopping there is safe.

### The trap: the letter exists, but it is spent

It is tempting to ask only whether each note letter appears somewhere in the magazine. The next picture does that on the same two words, `sells` and `lesson`.

<figure data-figure="only-exists"></figure>

Both l's of the note land on the same box, and the check passes. It never uses a letter up, so it can't tell one l from two.

Comparing the lengths doesn't help either. `lesson` is longer than `sells`, and the answer is still false.

### Cost

The magazine and the note are each read once, with constant work for each letter. That is O(n + m) time. There are only 26 letters, so there are at most 26 counts, and the extra space is O(1).

The Python code keeps the counts in a map from letter to count. The other languages use a list of 26 numbers, one for each letter from a to z. Both are a frequency count: how many there are of each kind of item.
