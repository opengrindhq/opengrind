## Ask every machine for every comic

Each comic needs a printer and then a binder. The hard part is choosing them, because a poor choice early can delay a comic much later.

All the comics are alike, so we can place them one at a time. For each machine we keep the minute it is free again. Then for each comic:

1. Ask every printer when it would be done with this comic. Take the earliest.
2. Ask every binder when it is free. Take the earliest.
3. Binding starts when the comic is printed and the binder is free, whichever comes later.

The picture below runs this on the fourth example. Watch comic 3: it is printed at 6, but no binder is free until 7.

<figure data-figure="every-machine"></figure>

This gives the right answer. But with `P` printers, every comic asks `P + binders` machines. For 100,000 comics and 10,000 machines of each kind, that is 2 billion questions. The time is O(comics × (P + binders)), and the space is O(P + binders).

## A heap of printers, then binders in order

Each comic asked every machine, but needed only one answer from the printers and one from the binders. We can have both ready.

### The next print

For the printers, we want the one that would finish its next comic first. Placing a comic changes that finish time for one printer only.

A min-heap keeps its smallest entry on top. So store one entry for each printer: the minute its next comic would be printed. Pop the top, give it the comic, and push the same printer back with its next finish time.

<figure data-figure="print-order"></figure>

The comics now come out in the order they are printed.

### The next binder

The binders need no heap. Every binding takes the same time, so the comic that starts binding first also ends first. Binders come free in the order they were taken.

So comic `j` gets the binder that comic `j - binders` used. One look back in the list of finish times says when it is free. The first `binders` comics find an unused one.

In the picture below, watch the purple minute. It is where that earlier comic lets go of its binder.

<figure data-figure="bind-order"></figure>

### Why it is correct

Taking the earliest bar each time gives the earliest print times these printers can produce. The first comic can't be printed sooner, nor the second, nor any later one. So no other plan has a comic ready for binding earlier.

The binders are all the same speed. Taking the printed comics in order, on the first free binder, never leaves a binder idle while a comic waits. A different order would only swap which comic is late.

### Idle is not the same as first to finish

The heap holds the minute a printer would finish, not the minute it is free. The picture below uses the wrong one.

<figure data-figure="idle-printer"></figure>

The slow printer is idle at 6, so it gets the last comic and finishes it at 12. The fast one would be done at 8. The result is 15 instead of 12.

### Cost

Building the heap costs at most O(P log P). Each comic costs one pop, one push and one look back. The total is O((comics + P) log P) time. The heap holds `P` entries and the list holds one finish time for each comic, so the space is O(comics + P).
