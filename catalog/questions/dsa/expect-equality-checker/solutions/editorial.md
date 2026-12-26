## Raise the error, catch it at the edge

The comparison is easy. What takes care is the reply: what each method says when its check fails.

Start with how a test library does it. A failed check raises an error that carries a message. So a small inner checker holds the value, compares, and raises "Not Equal" or "Equal" when its check fails. When the check passes, it returns `True`.

This question wants text back, not an error. So a thin outer class calls the inner checker and catches the error. It hands back the error's message, or `"true"` when nothing was raised.

The picture below follows two calls of the first example. Watch the red line: the error stops at the outer class.

<figure data-figure="raise-path"></figure>

### Why it's correct

The inner checker raises exactly when a check fails, and each method raises its own message. The outer class changes nothing on the way: it passes on the message it caught.

Catch only the kind of error the inner checker raises. Catching every kind would report a real bug as a failed check.

### Cost

Each call makes one comparison, so it takes O(1) time. The checker holds one number, so it takes O(1) space. The extra work is in the code: two classes, and an error that is raised only to be turned back into text.

## Hold the value, reply with text

The caller wants text, so the method can return the message itself. That removes the error and the second class. It does not lower the cost, which was already constant. It leaves less code to get wrong.

The constructor stores `val`, and no call changes it. Each method makes one comparison. It returns `"true"` when the check passes and its own message when it fails.

The picture below plays all four calls of the first example. The table holds a reply for each case. Watch which cell each call lands in.

<figure data-figure="four-cases"></figure>

### Why it's correct

Two integers are either the same or different, and there are two methods. That makes four cases, and the table shows all of them. The methods are opposites, so in each column one passes and the other fails.

A failure message says what was found. `to_be` fails only when the values differ, so it says "Not Equal". `not_to_be` fails only when they are the same, so it says "Equal".

It is tempting to name each message after its method instead. The picture below runs that version on the test `trap-messages-not-swapped`.

<figure data-figure="swapped"></figure>

Three more slips break it:

- **Returning `"false"`.** A failed check must reply with its message. The test `trap-to-be-fails` holds 15 and asks about 16.
- **Copying the message too.** Copy `to_be`, flip the comparison, and "Not Equal" may stay behind. The test `trap-not-to-be-fails` holds 9 and asks about 9.
- **Comparing with Python's `is`.** It asks whether two names point at one object, not whether two numbers are equal. Small numbers are shared, so it seems to work. Two equal large numbers can be separate objects, as in the test `trap-big-equal-values`.

### Cost

Each call is one comparison, so it takes O(1) time. The checker holds one number however many calls arrive, so it takes O(1) space.
