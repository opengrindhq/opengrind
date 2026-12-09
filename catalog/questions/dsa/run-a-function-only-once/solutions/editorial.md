## Remember whether it has run

Give the wrapper one yes/no field, `ran`, that starts as false. Each call looks at it first:

- If `ran` is true, the function has already run once. Return an empty list and do nothing else.
- Otherwise set `ran` to true, run the function on `args` (here, their sum) and return the result in a one-item list.

Why a separate field? The tempting shortcut is to store the first result and treat "a result is stored" as "the function has run". That breaks as soon as the result looks like "nothing": a sum of 0 is falsy in Python and JavaScript, and a sentinel such as -1 is also a sum the function can return. A flag that only ever means "has run" has no such clash.

Setting the flag before or after running the function gives the same answers here. Setting it first is safer in general: if the wrapped function throws, or calls the wrapper again from inside, it still won't run twice.

Each wrapper owns its flag, so two wrappers are independent. A global or static flag would make every wrapper after the first return an empty list.

The tests check only what each call returns, so they can't tell a wrapper that runs the function every time and hides the result from one that runs it once. The task still asks that it run once, and the flag is what makes that true.

There is no need to keep the first result: later calls return an empty list, not the earlier answer.

Each call costs `O(1)` beyond the wrapped function itself, which runs once and costs `O(n)` for `n` arguments. The wrapper uses `O(1)` space.

### Walkthrough

Example 1 makes a wrapper, then calls it with `[3, 4, -2]`, `[10]` and `[3, 4, -2]`.

| Call | `ran` before | What happens | Returns |
|---|---|---|---|
| `OnceWrapper()` | | `ran` starts false | null (constructors return nothing) |
| `call([3, 4, -2])` | false | set `ran`, sum is `3 + 4 - 2 = 5` | `[5]` |
| `call([10])` | true | function not run | `[]` |
| `call([3, 4, -2])` | true | same arguments as the first, still not run | `[]` |
