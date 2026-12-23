## Scan the stack every time

A stack gives up only its top. But the largest value can sit anywhere, even at the bottom.

The simplest way is to go and look. Keep the values in a list, with the newest at the end. `push`, `pop` and `top` use only the end. `peek_max` reads every value and returns the largest. `pop_max` does the same, then removes the copy nearest the top.

The picture below steps through the first example, one call at a time. A brace marks the values a call had to read.

<figure data-figure="scan"></figure>

Watch `peek_max` and `pop_max`. They read the same three values, one call after the other, because the first look left nothing behind.

It is always right. But each of those two calls takes O(n) time, for n values in the stack. With 50,000 values and 50,000 calls to `pop_max`, that is over a billion reads. Space is O(n).

## Two structures that share one id per value

A max-heap always has the largest value in front, and adding or taking one costs O(log n). So keep every value in both a stack and a max-heap. The stack answers `top` and `pop`. The heap answers `peek_max` and `pop_max`.

The trouble is keeping them in step. When `pop_max` takes a value from the front of the heap, its copy may be deep in the stack. Finding it there would be the slow scan again.

So don't look for it. Give every push an id: 0, then 1, then 2. Both structures store that id. When either one gives up a value, mark its id as gone and leave the other copy where it lies. A gone id does no harm until it reaches the end that gets read. So before reading either end, drop the gone ids there. This is called lazy deletion.

The picture below runs this on the third example. A crossed-out value is gone from one structure and still lies in the other.

<figure data-figure="shared-ids"></figure>

Watch id 2. `pop_max` takes it from the heap, and it stays in the stack under a newer value. Two calls later it is on top, so `top` drops it. The last call does the same at the front of the heap, twice.

### Why it is correct

Every id that is still in the stack is in both structures, because a push adds to both and only a gone id is ever dropped. So once the end being read shows an id that is not gone, it is the right one: the newest left in the stack, or the largest left in the heap.

Ties need care. The heap holds pairs of value and id, and between equal values the larger id goes in front. That id was pushed later, so it is nearer the top. Letting the older copy win fails the `tie-remove-top` test. After pushes of 5, 3 and 5, `pop_max` must take the newer 5, so that `top` returns 3.

The mark matters just as much. If `pop_max` doesn't mark the id, the stack still shows a value that has left. The `forgets-stack` test catches that.

### Cost

Let n be the number of pushes. A push into the heap, or a removal from it, takes O(log n) time.

One call may drop many gone ids. But each id is dropped at most once from the stack and once from the heap, so over all the calls there are at most 2n drops. Averaged over the calls, `top` takes O(1) time, and every other call O(log n). A cost averaged this way is called amortised.

Gone ids can lie in the heap for a long time, and every pushed value is kept by its id. So space is O(n) for n pushes, even when the stack itself is short.
