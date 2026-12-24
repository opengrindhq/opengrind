## Flatten the whole list again on every call

Reading a nested list aloud from left to right is easy. The hard part is stopping after each integer and finding the place again at the next call.

The simplest iterator doesn't try. It remembers only how many integers it has returned. On every call it walks the whole nested list, copies the integers into a plain list, and looks at that position.

The picture below shows what each call copies on the first example. Count the rows.

<figure data-figure="every-call"></figure>

The answers are right, because the copy is the same every time. But each call costs O(n), where `n` counts the integers and the lists together. Returning everything takes O(n²) time. The large tests are too slow for it.

## Flatten everything in the constructor

The copy never changes, so make it once. The constructor walks the nested list and keeps the integers. We store them in reverse, because taking one off the end of a list is cheap.

<figure data-figure="copy-once"></figure>

Now the walk takes O(n) time once, and every call takes O(1). For a caller who reads everything, that is fast.

The weak point is in the last step of the picture. The iterator does all the work and holds every integer, even for a caller who wants only one.

## Keep a stack of the open lists

We want to walk only as far as the caller has asked. So the walk must pause between calls. What does it have to remember?

The picture below pauses after the first integer. Watch the lists around it.

<figure data-figure="place"></figure>

We only need the lists we are inside, and how far we are in each. Everything before those places is returned. Everything after them can be found from them.

The list we entered last is the first one to finish. So keep the lists on a stack, a pile where the last one added comes off first. Each entry, often called a frame, holds a list and how many of its items are passed.

`has_next` looks at the top list and does one of three things:

- **The list is finished:** take it off and look at the one below.
- **The next item is an integer:** return true, and leave it where it is.
- **The next item is a list:** count it as passed, then put it on top.

It repeats until it reaches an integer or the stack is empty. `next` then returns that integer and counts it as passed.

The picture below runs every call of the first example. Watch the stack grow and shrink.

<figure data-figure="open-lists"></figure>

### Why it's correct

Items are passed from left to right, and a list is read to its end before the walk goes on to what follows it. That is the order we read in. This is a depth-first search that can pause.

A list counts as passed before we step into it. So when it comes off, the list below is already at the item after it, and nothing is read twice.

`has_next` never passes an integer. Calling it again finds the same one, as the test `repeat-has-next` checks.

### The trap: an empty list

It is tempting to answer false when the next item is an empty list. The picture below does that on `[[1], [], [[]], 2]`.

<figure data-figure="empty-is-not-the-end"></figure>

An empty list needs no rule of its own. It goes on the stack, is finished at once, and comes off.

Answering true for any list is wrong too: it may hold no integer at all, as in `[[], [[]]]`. So `has_next` has to walk on until it sees an integer.

### Cost

Each integer is passed once. Each list goes on the stack once and comes off once. So reading everything takes O(n) time in total. One `has_next` can be slow, when it goes past many empty lists, but that work is never repeated.

The stack holds only the lists around the current place. That is O(d) space, where `d` is the deepest nesting, here at most 101 lists with the outer one.
