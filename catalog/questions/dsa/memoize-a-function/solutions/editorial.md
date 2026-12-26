## Generic memoize wrapper, recursion through the cache

A wrapper that remembers each answer sounds like a few lines. The hard part is that Fibonacci calls itself, and those inner calls count too.

Start with the plain way: `fib(n)` calls itself for `n - 1` and `n - 2` and adds. The picture below shows it for `call(5)`, with only the final answer stored. Watch the orange numbers.

<figure data-figure="direct"></figure>

The answer is right, but the function ran 15 times for 6 different numbers. This gets out of hand quickly. `call(30)` runs it 2,692,537 times, and `call(1000)` never finishes.

The repeats happen because `fib` calls itself directly, so its inner calls never look at what is stored. Send them through the wrapper too, and each number runs once.

The wrapper keeps a cache, a map with one box for each argument list. On a request it looks at the box first:

- If the box is full, return what it holds.
- If it is empty, add 1 to the count, run the function, fill the box and return the result.

The picture below makes the same request, then makes it again. Watch the count stop at 6.

<figure data-figure="through-wrapper"></figure>

### Why it's correct

The function is pure, so a stored result is always the right one. A number runs only while its box is empty, and running it fills the box. The numbers get smaller at each step, so no number waits for itself. The cache belongs to the object, so this holds across all its calls.

The box is found by the whole argument list, in order. That is why `f(1, 2)` and `f(2, 1)` never share a result.

### Three near misses

**Testing the value.** `fib(0)` is 0, and 0 counts as false in Python and JavaScript. The picture below runs that mistake on the test `zero-asked-twice`.

<figure data-figure="stored-zero"></figure>

**A new cache in each call.** One call looks right, but nothing is left for the next. On `repeat-same-n`, asking for 9 twice gives a count of 20, not 10.

**Storing only the final answer.** This is the first picture. On `larger-after-smaller`, the count after `call(4)` is already 9, not 5.

### Cost

A stored result takes O(1) time. A new number costs one run and one addition, so the first `call(n)` takes O(n) time. The cache takes O(n) space and never shrinks.

The waiting calls take O(n) space as well. At `n = 1000` they go past Python's default recursion limit, so the code raises it.

## Fill the cache from the bottom

The recursion for `n` ends up filling every box from `n` down to 0. A loop can fill the same boxes from 0 up. The two boxes each sum needs are then always full, so nothing has to wait.

The picture below runs the second example on one object. Watch where the second request starts to fill.

<figure data-figure="from-zero"></figure>

The same boxes get filled, once each, so the results and the count match the recursion. The count is simply the number of full boxes.

One case needs care: `call(0)` or `call(1)` on a new object must fill only its own box. The recursion would ask for nothing else, so the code handles these two before the loop.

### Cost

A stored result takes O(1) time. Any other `call(n)` takes O(n), because the loop passes the full boxes too. The cache takes O(n) space. This saves no runs over the recursion. What it removes is the deep stack of waiting calls.
