## Stack of count tables

The number that multiplies a group comes after the group. While we read the names inside, we don't know yet how many copies they have.

One way is to write every copy out. `(NaCl)2Na` becomes `NaClNaClNa`, and then we count names. It is correct, but a number in the formula can be as large as 2,147,483,647. A formula of a few characters could then need billions of names.

### Let the group wait

We don't need the copies written out. Two copies of a group hold twice as much of everything in it. So count one copy, wait for the number, and multiply once.

Until then, the group's counts must stay apart from the counts outside it. So each group gets its own count table, a map from name to count:

- **A name** adds its number to the current table. With no number, it adds 1.
- **A `(`** starts a new, empty table.
- **A `)`** ends the group. Multiply its counts by the number after the `)`, and add them to the table outside. With no number, multiply by 1.

The picture below runs this on the third example, `(NaCl)2Na`. Watch the last `Na`: it is outside the group, so the 2 doesn't touch it.

<figure data-figure="one-group"></figure>

### Groups inside groups

Several groups can be open at once. The one that opened last must close first, so its table is needed first. A stack gives exactly that: you add and take only at the top.

The picture below runs the fourth example. Each closed group moves only one table down. The inner group's counts join the outer group, and the outer number then multiplies them too.

<figure data-figure="nested"></figure>

When the string ends, one table is left. Sort its names, and write each total that is more than 1 after its name.

### Why it is correct

Each table always holds the counts for one copy of its own group, as far as we have read. A name keeps that true, because it goes to the innermost open group, the one it is in.

A `)` keeps it true as well. The closed group is complete, so its counts times its number are exactly what it adds to the group outside. The bottom table stands for the whole formula, so at the end it holds the answer.

### Two slips

**Ignoring the number after a `)`.** On `Fe(C5H5)2`, that counts one copy of the group and returns `C5FeH5`. The answer is `C10FeH10`.

**Reading at most two letters for a name.** A name can have any number of small letters. The picture below shows what happens on `Uub2Uuo`. Two different elements end up in one count.

<figure data-figure="short-names"></figure>

So keep reading while the next character is a small letter. Do the same for digits, because a number can have more than one.

### Cost

Let `n` be the length of the formula and `k` the number of different names. Real element names are short, so we count work on one name as constant.

Each character is read once. Each `)` adds at most `k` counts to the table below, so all of them together cost O(n × k). Sorting the names adds O(k log k). The C++ code uses maps that keep their names sorted. That saves the final sort, but each update costs O(log k).

The stack has one table for each open group, and one for the whole formula. Together they hold at most one count for each name read, so the space is O(n).
