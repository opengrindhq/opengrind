## Strip the valuable pair with a stack

An `a` between two `b`'s can go with either one. One way it scores `x`, the other way `y`. So each removal may spoil another.

We could try every order of removals, but there are far too many. Let's see what the order really changes.

### The number of pairs is fixed

Call an unbroken run of `a`'s and `b`'s a stretch. Any other letter is a wall: it never goes, so pairs never form across it.

Every removal, `ab` or `ba`, uses one `a` and one `b`. While a stretch still has both letters, some `a` stands beside some `b`, so another removal is possible. It ends when one letter runs out. The number of removals is therefore the smaller of its two counts, in any order.

Only the mix can change. The picture below runs a wrong idea on `bababa`, where `ba` is worth more. It removes every `ab` first. Count its pairs, and look at what each one scores.

<figure data-figure="cheaper-first"></figure>

It removes three pairs, as any order would. But two of them score 1 point instead of 9, so it gets 11, not 27.

So get as many of the pair worth more as you can. Then take the other pair from what is left. Choosing the better removal first like this is called a greedy choice.

### One scan for each pair

Say `ab` is worth more. Read the string once and keep the letters not yet removed. When a `b` arrives and the last letter kept is an `a`, both go. Otherwise, keep the new letter.

A removal joins the last kept letter to the next one read, so that is the only place a new pair can form. We add and take letters at one end only, so the kept letters form a stack.

Then scan what is left the same way for `ba`. When `ba` is worth more, swap the two scans.

The picture below runs both scans on `aabbbacb`. Watch two things: the second `b` that goes, which pairs with the very first letter, and the `ba` that waits for the second scan.

<figure data-figure="two-scans"></figure>

### Why it is correct

An `ab` always joins a `b` to an `a` from earlier in its stretch. The scan leaves a `b` unpaired only when no earlier `a` is free. So no order makes more `ab`'s. Taking `ba`'s along the way can't help either, because that only uses up letters.

After the first scan, each stretch is some `b`'s followed by some `a`'s. The second scan removes `ba` until one letter runs out. So we reach the fixed number of pairs, with as many of the better pair as possible.

### Two traps

- **Stopping after one scan.** On `xabbay` with `x = 3` and `y = 2`, the first scan scores 3 and leaves `xbay`. The `ba` in it is worth 2 more.
- **Taking both kinds in one scan.** On `aba` with `x = 1` and `y = 10`, such a scan takes `ab` at once. It scores 1, but the answer is 10.

### Cost

In each scan, a letter goes on the stack at most once and comes off at most once. So this is O(n) time. The stack may hold every letter: O(n) space.
