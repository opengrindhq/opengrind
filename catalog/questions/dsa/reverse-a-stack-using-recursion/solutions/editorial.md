## Recursive insert at the bottom

With a second stack this is easy. Pop every element from the first and push it onto the second, and the order turns over. Here we have only one stack, and we can only touch its top.

Recursion gives us somewhere to keep things. A call that pops an element can hold it in a variable while it waits for another call to finish. So the waiting calls can hold every element we take off.

Now look at one element, the top. In the answer it must be at the bottom. Take it off, and reverse what is left. That is the same job on a smaller stack, so the function can call itself. The picture below shows what is left to do after that.

<figure data-figure="one-move"></figure>

Once the rest is reversed, one move finishes the job: put the old top under everything else. That needs a helper, because we can't reach the bottom directly.

The helper is recursive too. If the stack is empty, it pushes the value, which becomes the bottom. Otherwise it pops one element, calls itself on the shorter stack, and pushes that element back.

The picture below runs both functions on `[1, 2, 3]`. Watch the stack empty each time an element goes to the bottom, and see which call holds each missing element.

<figure data-figure="whole-run"></figure>

### Why it's correct

The helper pushes its value only when the stack is empty, so the value is at the bottom. Each waiting call then pushes back the one element it holds. The last element taken off returns first, so the elements above keep their order.

The main function stops at one element, which is its own reverse. For a taller stack, assume the rest comes back reversed. Placing the old top under it gives the whole stack reversed. So two elements work because one does, three work because two do, and so on.

### The near miss

It is tempting to swap the bottom and the top and stop there. That works for up to three elements, because a single middle element stays where it is. On `[1, 2, 3, 4]` it gives `[4, 2, 3, 1]`, but the answer is `[4, 3, 2, 1]`.

### Cost

Placing one value under `k` elements takes `k` pops and `k + 1` pushes. The main function does this for `k = 1` up to `n - 1`. Together with its own pops, that makes `(n - 1) × (n + 2)` operations, so the time is O(n²). Three elements take 10 operations, the 10 steps above. A hundred take 10,098.

At the deepest point about `n` calls are waiting, and each holds one element. That is O(n) space for the recursion.
