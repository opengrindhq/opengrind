## Put each number in front

A fall is the hard part. A number followed by a fall needs a smaller number next, so writing the smallest number at once can leave nothing to follow it.

So take the numbers 1, 2, 3 and so on, and don't write one while its letter is `D`. Hold it in a list instead. A later number must be written before the smaller ones already held, so each new number goes to the front. A rise, or the end of the pattern, ends the run of falls. Then write the list from its front and empty it.

The picture below does this for `DDI`. Watch the teal numbers: they have to move each time.

<figure data-figure="front-list"></figure>

The answer is right. The moving is what costs time. With 100,000 falls in a row, the last number moves 100,000 others, and all the moves add up to about 5 billion. That is O(n²) time in the worst case, and O(n) space for the held numbers.

## Hold numbers until the next rise

We only need the held numbers newest first. A list doesn't have to be stored in that order to be read in it.

So put each new number on top of a pile, and empty the pile from the top. The numbers went on rising, so they come off falling. Nothing already on the pile ever moves. The picture below builds the same answer for `DDI`.

<figure data-figure="pile"></figure>

A pile where you add and take only at the top is called a stack. In code it is a list used at its end.

### Why it is the smallest

Two lists are decided at the first position where they differ. So each position, from the left, should hold the smallest number it can.

A position followed by two falls needs two smaller unused numbers after it. The least it can hold is therefore the third smallest unused number. That is exactly the number on top when the pile is emptied. The picture shows this on the third example. Watch positions 2 to 4.

<figure data-figure="runs"></figure>

Each time the pile empties, the numbers written so far are the smallest ones. Every number still to come is larger, so the rise holds without a check.

### Two slips

Writing the held numbers in the order they came makes the run go up. The test `DI` catches it:

<figure data-figure="same-order"></figure>

You can also start from 1 to n in order and turn each run round in place. That works too, if you turn all of the run's numbers. A run of two falls has three, not two. Leaving out the last one fails on `DDI`:

<figure data-figure="one-short"></figure>

The single letter `D` catches it too: the answer must be 2, 1.

### Cost

Each number goes on the pile once and comes off once, so the time is O(n). The pile can hold every number when the pattern is all falls, so the space is O(n). Both ways write the same answer. What the pile saves is all the moving.
