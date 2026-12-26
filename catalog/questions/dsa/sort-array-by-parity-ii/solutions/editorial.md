## Search the odd slots from the start each time

It's easy to see that a number is in the wrong place. The work is in finding the number to trade it with.

Call each place in the list a slot. A slot with an even index is an even slot, and it must hold an even number. A slot with an odd index is an odd slot, and it must hold an odd number.

Take the even slots one at a time. If a slot holds an even number, leave it. If it holds an odd number, search the odd slots from index 1 until one holds an even number. Each of the two numbers is where the other belongs, so one swap fixes both slots.

The picture below runs this on example 4. Even numbers are green and odd numbers are orange. The grid has a row for each even slot, and blue cells are the odd slots its search looked at.

<figure data-figure="search-again"></figure>

It is correct, but look at the grid. Slot 1 already held an odd number at the first search. Every later search looks at it again.

With `n` numbers there are up to `n / 2` searches, and each can pass up to `n / 2` slots. That is O(n²) time. For 20,000 numbers with all the evens first, it makes about 12.5 million looks. The copy of the list takes O(n) space.

## Keep your place in the odd slots

A search passes an odd slot only when that slot holds an odd number. So that slot is already right, and it stays right, because we only swap at the slot where a search stops. No later search needs to look at it.

So don't start again. Keep `odd_slot` where the last search stopped, and let the next one go on from there. In the code, one line moves: `odd_slot = 1` is set once, before the loop.

The picture below runs this on the same list. Watch the crossed cells. Those are looks the first version made and this one saves: six looks in place of nine.

<figure data-figure="keep-place"></figure>

Two positions that each walk forward through the list are called two pointers. Here one walks the even slots, and the other walks the odd slots.

### Why it's correct

Half the slots are even slots, and half the numbers are even. So each odd number in an even slot leaves one even number stuck in an odd slot. Whenever we need an even number, there is one at `odd_slot` or after it, and the search never runs off the end.

After the last step, every even slot holds an even number. That uses up all the even numbers. The odd slots can only hold odd ones, so we never have to check them.

The search itself can't be left out. A tempting shortcut swaps with the next odd slot without looking at what it holds. On `[1, 1, 2, 2]` it swaps the first 1 with the other 1, and index 0 is still wrong.

### Cost

`odd_slot` only moves forward, so all the searches together pass at most `n / 2` slots. The walk over the even slots visits `n / 2` more. That is O(n) time.

The code works on a copy, which takes O(n) space. The swaps need no second list, so doing them inside `nums` would take O(1) extra space.
