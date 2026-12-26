Write a class `OnceWrapper` that wraps one fixed function and lets it run only once.

The wrapped function takes a list of integers and returns their sum. The sum of an empty list is `0`.

`OnceWrapper` has:

- `OnceWrapper()`: makes a new wrapper. Nothing has run yet.
- `call(args)`: on the wrapper's first call, runs the function on `args` and returns a list holding just the sum. On every later call, whatever `args` holds, it does not run the function again and returns an empty list.

The empty list stands for "nothing": a later call has no result. A first call always returns one value, even when the sum is `0` or negative.

Each wrapper keeps its own state: a new wrapper's first call runs the function, even if another wrapper has already run.

The picture below shows the calls of the first example.

<figure data-figure="question"></figure>

The tests check only what each call returns. They can't see whether the function ran, but your wrapper must not run it again.

## Constraints

- `1 <= ` number of calls to `call` per wrapper `<= 10^4`
- `0 <= args.length <= 100`
- `-10^5 <= args[i] <= 10^5`
