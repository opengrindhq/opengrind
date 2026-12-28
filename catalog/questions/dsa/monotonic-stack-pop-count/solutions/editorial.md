## One pass with a stack

The rules tell us exactly what to do. What's hard is trusting them: one pulse can remove many others, so there is a loop inside a loop. With 100,000 pulses, is that too slow?

Without a stack, it can be. A pulse is removed by the first later pulse that is at least as strong. So we could take each pulse, look ahead for one, and count the pulses that find it. If the pulses only get weaker, every look runs to the end. That is about 5 billion looks, or O(n²) time.

The stack saves those looks. **A pulse goes on only when the stack is empty or its top is stronger. So the stack gets weaker from bottom to top.** The weakest pulse is always on top. If the new pulse can't remove the top, it can't remove anything below, and one check settles it.

A stack kept in order like this is called a monotonic stack.

The picture below runs the code on the fourth example. Watch the 4: it takes off a 2 and a 3, then meets the 6 and stops.

<figure data-figure="one-at-a-time"></figure>

### Why the loop inside is cheap

Don't ask how many pulses one arrival can remove. Ask how many times one pulse can be removed. It goes on the stack once, and once it comes off it never returns. So the answer is at most once.

The next picture adds this up. Every pulse handled is either removed or still on the stack, so the two rows always add up to the pulses handled.

<figure data-figure="two-places"></figure>

### The slip with equal pulses

The rule says less than **or equal**. Writing `<` in place of `<=` leaves equal pulses on the stack, and they are never counted. On `[4, 4]` it returns 0, and the answer is 1. The picture below shows it on three equal pulses.

<figure data-figure="equal-stays"></figure>

Two more slips are common:

- **Using `if` in place of `while`.** Each pulse then removes one other at most. On `[3, 1, 4, 1, 5]` that gives 2, and the answer is 4.
- **Reading the top of an empty stack.** The first pulse always finds the stack empty, so check for that before you look at the top.

### Cost

Over the whole run there are `n` pushes and at most `n - 1` removals. Each pulse also makes at most one check that removes nothing. So this is O(n) time.

If the pulses only get weaker, all of them stay on the stack, so it is O(n) space.
