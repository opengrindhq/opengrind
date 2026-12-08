Design a data structure that collects integers and answers, on request, whether two of the stored numbers add up to a given value.

It needs two operations:

- `add(number)` stores `number`. It returns nothing.
- `find(value)` returns `true` if two different stored entries add up to `value`, and `false` otherwise.

"Different" means different entries. The same number can be used twice only if it was added twice.

The collection starts empty.

## Constraints

- `-10^5 <= number <= 10^5`
- `-2^31 <= value <= 2^31 - 1`
- At most `10^4` calls are made to `add` and `find` in total.
