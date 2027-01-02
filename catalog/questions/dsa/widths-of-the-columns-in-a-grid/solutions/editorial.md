## Scan once, keep the widest per column

The widest entry is not always the largest number. In the first example, `-100` is the smallest entry of its column and the widest.

So look at what is written, not at what the number is worth. Turn each entry into text and count its characters. The minus sign is then counted like any other character, and `0` counts as one.

The simplest way writes down the count for every entry, in a second grid of the same shape. Then it looks down each column of counts for the largest one. That reads every entry once, which is fast. But it keeps `mn` counts to produce only `n` widths.

### Keep one number per column

A column's width depends only on its own entries. Once a count is smaller than another in its column, it can never matter again. So keep a single number for each column: its width so far.

Start every width at 0. Read the grid row by row and count each entry's characters. If the count is larger than its column's width so far, raise the width. Otherwise leave it alone.

Watch the bottom row in the picture below. It is all the code remembers.

<figure data-figure="scan"></figure>

This saves memory, not time. In the worst case every entry still has to be read, because any one of them could be the widest.

### Why it is correct

After each step, a column's width so far is the largest count among the entries read in that column. A larger count replaces it, and a smaller or equal one leaves it true. After the last entry, that covers the whole column. An entry never touches another column's width, so reading by rows mixes nothing up.

Starting at 0 is safe. Every entry takes at least one character, so the first row always replaces the zeros.

### The trap: the minus sign

It is tempting to count digits only, perhaps by taking the absolute value first. Here is that mistake on the same grid.

<figure data-figure="sign-dropped"></figure>

Column 1 comes out right by luck, as `12` is as wide as `-4`. The test `sign-trap` has no such luck: `-99` needs three characters, and nothing else in the column does.

Counting digits with a loop that divides by ten has its own trap. It stops at once on `0` and counts nothing, so `0` needs a case of its own.

### Cost

There are `mn` entries, and each has at most 11 characters, so the work on one entry is constant. The time is O(mn). We keep one width per column, so the space is O(n), and that list is the answer itself.
