## Walk the tree from the king

Listing a family in order sounds easy, until someone in the middle dies. Their name has to go, but their children must keep the same places in line. New children also keep arriving, and each one belongs somewhere in the middle of the list.

### Keeping the finished list is slow

One way is to store the line itself and fix it after every call. A new child goes after everyone who is already below the parent. So each birth has to find where the parent's line ends, then move everyone behind it along by one.

That can touch every member. With 100,000 births it comes to billions of moves, for a list that is asked for at most 10 times. We should do little on a birth, and the work only when someone asks.

### A line is built from smaller lines

The picture below uses the fourth example. The king comes first, then the whole line of each child, oldest first. Watch what the death of bea does to the row.

<figure data-figure="whole-line"></figure>

Only one name is crossed out. A death hides a person, but it doesn't change who is whose child. So the family tree can stay exactly as it is.

### What to store

Keep each parent's children in a list, in birth order. A new child is the youngest, so adding to the end keeps the list sorted by age. Keep the dead in a set, a collection that can quickly say whether a name is in it.

<figure data-figure="records"></figure>

Each birth and each death is one write.

### Why not take the dead out of the tree?

It is tempting to remove the dead person from their parent's list. Then the list can't reach them, but it can't reach their children either. The picture below tries it on a king, mia, with a child, a grandchild and a great-grandchild.

<figure data-figure="cut-out"></figure>

Two living people are lost. The dead have to stay in the tree, because the way to their children goes through them.

### Listing the living

Now walk the tree from the king. After a person come their children, and those come before anyone who was already waiting. So the person who started waiting last is needed first. A stack gives back the last thing put on it, so it fits.

Start with the king on the stack. Pop the top person and list them if they are alive. Then push their children, youngest first, so the oldest ends on top. Do this for the dead too. Repeat until the stack is empty.

In the picture below, watch cal and fay. They go on in the first step, and wait there until dot and gil are listed.

<figure data-figure="walk"></figure>

This order, a person first and then each child's whole line, is called preorder. The walk is a depth-first search with an explicit stack.

### Why the order is right

Each person on the stack stands for their whole line. From top to bottom, those lines are in the right order. Popping a person puts their children in the same place, the oldest on top. That is how the rules build the person's line, and nothing underneath moves.

The push order matters. If the oldest child is pushed first, the youngest ends on top and comes out first. On the fourth example the list would start abe, fay, and bea's children would come last.

### Cost

A birth or a death is one write, so each takes O(1) time. A report pops each of the `m` members once, so it takes O(m) time. With at most 10 reports, that is about a million pops in all.

The lists, the set and the stack hold each member at most once, so the space is O(m).

Recursion gives the same order in fewer lines. But a family can be one line of 100,000 people, each the only child of the one before. Recursion would need a call open for every one of them, and many languages run out of call stack long before that. Our own stack never holds more than one person there.
