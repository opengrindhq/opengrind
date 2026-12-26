Build a class `Memoizer` that wraps a pure function, one whose result depends only on its arguments. The first time it sees an argument list it runs the function and stores the result. When the same argument list comes again it returns the stored result without running the function.

A real wrapper takes any function and any number of integer arguments, and `f(1, 2)` and `f(2, 1)` are different argument lists. The tests can't pass a function in, so the wrapped function here is fixed: Fibonacci, with `fib(0) = 0`, `fib(1) = 1` and `fib(n) = fib(n - 1) + fib(n - 2)`, every result taken modulo `1,000,000,007`. It takes one integer `n`.

- `Memoizer()` starts with nothing stored and a count of 0.
- `call(n)` returns `fib(n)` modulo `1,000,000,007`.
- `compute_count()` returns how many times the wrapped function has really run since the object was made.

<figure data-figure="question"></figure>

The recursive steps of Fibonacci go through the wrapper too. So `fib(n)` asks the wrapper for `fib(n - 1)` and `fib(n - 2)`, and each of those is run only if its result isn't stored yet. On a fresh object, `call(1000)` runs the function once for each `n` from 0 to 1000, and a second `call(1000)` runs nothing. The base cases count: `call(0)` on a fresh object runs the function once, and `call(1)` runs it once without needing `fib(0)`.

You don't have to recurse. Any order that ends with the same results stored and the same count is right.

## Constraints

- `0 <= n <= 1000`
- At most `2000` calls in total to `call` and `compute_count`.
- A recursive solution goes about `1000` calls deep.
