## Mark the reached group, then check its entries

The bug sits in one method, but it spreads along the calls. Whatever the buggy method calls is suspicious, and so is whatever those methods call. We can't say what may be cut until we know that whole group.

A simple way to find it is to sweep over the list of calls again and again. Each time a marked method calls an unmarked one, mark it. Stop when a sweep marks nothing. If the calls are listed in a bad order, each sweep marks only one more method. That can take `n` sweeps over up to 200,000 calls, which is far too slow.

### Find the group

A method's calls never change, so each method needs reading only once. First list the calls by caller. Then keep a stack of suspicious methods whose calls we haven't read yet.

Take a method off the stack and look at each method it calls. If that one is new, mark it and put it on the stack. If it is marked already, skip it.

The picture below runs this on the fourth example, where method 1 has the bug. Watch methods 5 and 3. Each calls a method that is marked already.

<figure data-figure="mark-group"></figure>

Following the calls this way, with a stack, is called depth-first search. A queue would mark the same methods in another order.

### Look for a call from outside

Now every call is one of three kinds:

- It ends outside the group. The method it needs stays, so a cut does no harm.
- It runs inside the group. Both ends are cut together.
- It starts outside and ends inside. A method we keep would call one that is gone.

Only the third kind blocks the cut. Two lookups in the marks tell which kind a call is, so one pass over the calls is enough. The picture below continues the same example.

<figure data-figure="check-calls"></figure>

In the first example, the third call comes in from outside. The rule is all or nothing, so we return every method at once.

<figure data-figure="outside-call"></figure>

### Why it's correct

Every marked method was called by a marked one, so the bug really leads to it. When the stack is empty, every call from a marked method has been read. None leads to an unmarked method, so nothing is missing from the group.

The check has to wait until the group is complete. In `loop-back`, the last method in a circle calls the buggy one. Checked too early, that method isn't marked yet, so its call looks like one from outside.

A tempting shortcut checks only the calls into the buggy method itself. The picture below runs it on `outside-call-to-helper`, where another suspicious method is called from outside.

<figure data-figure="only-the-bug"></figure>

### Cost

Let `m` be the number of calls. Each method goes on the stack at most once, and each call is read at most three times: to list it, to follow it and to check it. That is O(n + m) time. The lists of calls take O(n + m) space, and the marks and the stack take O(n).

Keep the stack in a list of your own. On a chain of 100,000 methods, a recursive search would go 100,000 calls deep. That is far past Python's default limit, and can overflow the call stack in other languages too.
