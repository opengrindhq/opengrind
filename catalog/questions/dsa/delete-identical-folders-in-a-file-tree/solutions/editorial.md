## Label folders bottom up and count the labels

Two identical folders can sit anywhere, at any depth. Their paths tell us nothing. Only what is inside them counts.

The direct way is to compare every pair of folders, walking both sides all the way down. With 20,000 folders that is about 200 million pairs, and each pair may need a long walk. The same insides are walked again and again.

A tempting shortcut is to compare only the names of the subfolders. The picture below runs it on two folders that each hold a `b`.

<figure data-figure="names-only"></figure>

The names match, but the two `b` folders hold different things. So a folder's description must cover everything below it, and still be quick to compare.

### One small number for everything inside

Suppose we already knew which subfolders are identical. Then two folders need only one short check: the same names, with identical subfolders under them.

So give each folder a number, its label, with equal labels for identical folders. An empty folder gets 0. Any other folder is written as a short text: its subfolders in name order, each with its label, such as `new:0 old:0`. Look that text up in a hash map, a dictionary from text to label:

- **The text is there.** The folder matches an earlier one and takes the same label.
- **The text is new.** It gets the next free label.

First we build the tree of folders from the paths. Then we visit it bottom up, because a folder needs its subfolders' labels first. That order is called post-order.

The picture below runs this on the third example. Watch the three folders called `rock`: two get the same label, and the third does not.

<figure data-figure="labels"></figure>

Along the way we count how many folders have each label. Empty folders are never marked, so they are left out of the counts.

### Delete from the top

Now walk down from the top level. If two or more folders have this folder's label, skip it and never look inside. Otherwise keep its path and go on into its subfolders.

<figure data-figure="delete"></figure>

The counts are finished before this walk starts, and it never changes them. That is the rule that the deletion runs once. In the fourth example, `maps` and `trips` look the same only after `tmp` and `old` are gone, so both stay.

### Why equal labels mean identical folders

Work up from the bottom. All empty folders are identical, and all have label 0. Higher up, two folders share a label only when their subfolders have the same names and the same labels. Those subfolders already match, so the whole folders match.

It works the other way too. Identical folders build the same text at every level, so no pair is missed. This needs the names in order: the same subfolders may be listed in a different order in `paths`.

### Cost

Let L be the total length of the paths, counted in names. Building the tree takes O(L) steps, and the tree has at most L folders. Each folder appears in just one text, its parent's, so all the texts together are O(L) long. Sorting the subfolder names adds a log factor, so the time is O(L log L). Copying the kept paths adds at most L names.

The space is O(L), for the tree, the texts and the answer.
