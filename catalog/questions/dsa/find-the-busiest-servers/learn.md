## Pattern

A simulation in arrival order, with a min-heap of busy servers by finish time and a Fenwick tree that counts the free servers by number.

## Key insight

Count the free servers numbered below the first choice. Skip that many, and the next free one is the server the walk would find. If none lies ahead, take the lowest free one.

## Questions that lead there

1. Show `question`. Who gets each request while every server is free?
2. How would you find the server for one request with no cleverness? Show `walk`, then step through it.
3. At the fifth request, every box in the column is filled. What happens to it?
4. At the last request, the walk runs off the bottom. Where does it go on?
5. With 50,000 servers, nearly all busy, how many does one request look at?
6. Which servers have finished when a request arrives? What would tell you the next one to finish at once?
7. In one column, suppose you know how many free servers are below the first choice. Which free server do you want, counting from the top?
8. What if that count is every free server there is? Show `count`, then step through it.
9. What can count the free servers below a number, and find free server number `r`, without looking at each one?
10. Does a dropped request change who is offered the next one first? Look at the fifth and sixth requests in `count` again.

## Traps

- **Busy at the finish time.** Ask: "One request ends at 3 and another arrives at 3. Is the server free?" Let them run `release-on-arrival`.
- **No wrap.** Ask: "The first choice is the last server, and it is busy. Where do you look next?" Let them run `wrap-needed`.
- **Losing the turn of a dropped request.** Ask: "Request 2 was dropped. Who is offered request 3 first?" Let them run `dropped-keeps-turn`.
- **Returning one server on a tie.** Ask: "Two servers handled the same number. What do you return?" Let them run `example-2`.

## Prerequisites

- A min-heap: adding an item, and removing the smallest.
- A Fenwick tree: a running count of 0s and 1s that can change, and finding the r-th 1.
- The remainder `%` for places on a ring.
