## Pattern

A hash map whose keys also keep their arrival order. The order gives the front of the queue, and the lookup says who is in it.

## Key insight

One structure can hold both the order and the membership. Each waiting value is a key: the first key is the front, and one lookup says whether a value is waiting.

## Questions that lead there

1. Show `question`. Follow the calls by hand. Which enqueue is refused, and what does each dequeue return?
2. How would you build this with only a list? Show `search-line`, then step through it.
3. Which calls read the waiting values, and which one never does? Why does enqueue have to look at all?
4. How many reads is that with nearly 50,000 values waiting and 50,000 lookups?
5. What finds a value in one step, without reading the others? What does a plain set of values forget?
6. Could one structure remember both? Show `one-lookup`, then step through it.
7. In that picture, what does `contains(60)` read now, and what did it read before?
8. When 50 leaves, what has to change? Why may it join again, and where does it stand?
9. How can the map take out its first key without moving the rest?

## Traps

- **Taking the newest value.** Some library calls remove the last key unless told otherwise. Let them run `pop-newest-trap`.
- **Remembering a value that has left.** With a queue and a separate set, both must change on every dequeue. Let them run `readd-after-leave`.
- **Moving a repeat to the back.** A refused value must keep its place. Let them run `example-1`.
- **Taking the front of an empty queue.** Ask what the first key is when there are no keys. Let them run `empty-dequeue`.

## Prerequisites

- A queue: add at the back, remove from the front.
- A hash map or a hash set, and why a lookup takes one step on average.
- A linked list, for how the map keeps its order.
