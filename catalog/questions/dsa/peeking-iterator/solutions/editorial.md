## Copy every value into a list

Drain the wrapped iterator into a list when the object is built. Keep a position into the list. `peek` returns the value at the position, `next` returns it and moves the position on, and `has_next` checks that the position is still inside the list. This is correct, and it is a fine first answer. It costs memory for every value, even though only one is ever needed at a time.

## Keep one value read ahead

Hold exactly one value: the one `next` will return. Read it in the constructor if the wrapped iterator has one. `peek` returns the held value and reads nothing. `next` takes the held value, then reads the following value into its place if the wrapped iterator has one, and returns the taken value. `has_next` asks whether a value is held, not whether the wrapped iterator has more.

The last point matters. Once the last value has been read into the hold, the wrapped iterator is empty, but a value is still waiting. Asking the wrapped iterator would say there is nothing left one step too early.

Take the values `[4, 7]`. The constructor reads 4 into the hold, and 7 remains in the wrapped iterator. `peek` returns 4 and changes nothing. `next` returns 4 and reads 7 into the hold. `has_next` is true. `next` returns 7 and the hold becomes empty, so `has_next` is false.

Each call is O(1) time, and the object keeps O(1) space. Copying into a list is O(n) space.
