## Remember whether it has run

A call sees only the numbers passed to it. Nothing in them says whether this is the first call or the thousandth.

The simplest wrapper runs the function on every call and returns the sum. Later calls then return a sum when they should return an empty list. It also does work nobody asked for: 10,000 calls with 100 numbers each make a million additions. Running the function and hiding the later sums would fix the answers, but not the wasted work.

So the wrapper itself must remember one thing between calls: has the function run yet? Store that as a flag, one true or false value that starts as false. Each call checks the flag before anything else:

- If the flag is false, set it to true, run the function and return the sum in a one-item list.
- If the flag is true, return an empty list.

The picture below runs the first example. Watch the crossed numbers: the third call passes the same numbers as the first, and they still go unread.

<figure data-figure="flag"></figure>

### Why it's correct

The flag starts as false, the first call sets it to true, and no line sets it back. So exactly one call finds it false, and that is the first.

The flag never looks at the numbers or the sum. A first call with no numbers is still the first call: it returns `[0]`, not an empty list.

Each wrapper has its own flag, so a new wrapper starts fresh. A flag shared by all wrappers would make the second wrapper's first call return an empty list. The test `two-wrappers` catches that.

### Two near misses

It is tempting to skip the flag and store the result. If a result is stored, the function must have run. The trouble is telling "a result" from "nothing yet".

**Asking whether the stored result counts as true.** In Python and JavaScript, 0 counts as false. The picture below runs that check on the test `zero-sum-first`.

<figure data-figure="zero-result"></figure>

**Starting the stored result at -1.** This number is meant to say "not run yet", but it is also a sum. The picture below shows the clash on the test `minus-one-first`.

<figure data-figure="minus-one-result"></figure>

A stored result can work if it starts as a value no sum can equal, such as `None` or `null`, and the check asks for exactly that value. The flag is plainer, and it works for any function, even one that returns `None`.

### Set the flag first

Setting the flag before or after the function runs gives the same answers here. Before is safer for other functions. If the function fails, or calls the wrapper again from inside, it still can't run twice.

### Cost

Checking and setting the flag takes O(1) time per call. The function runs once, which takes O(n) time for the `n` numbers of the first call. That is at most 100 additions, however many calls follow.

The flag takes O(1) space. The first sum is not stored, because no later call returns it.
