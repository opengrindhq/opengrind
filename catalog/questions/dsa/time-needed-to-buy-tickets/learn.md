## Pattern

Count each person's share of the seconds in one pass, instead of replaying every second.

## Key insight

Every second is one purchase, so count the tickets bought by the time person `k` is done. Person `k` finishes in round `tickets[k]`. Everyone up to `k` has a turn in all of those rounds. Everyone behind `k` misses the last one, because `k` buys before them and is done. So the limit is `tickets[k]` up to `k`, and `tickets[k] - 1` behind. Nobody buys more than they want.

## Questions that lead there

1. Show `question`. Who buys in the first second, and where do they go next?
2. How would you find the answer with no cleverness at all? Show `replay`, then step through it.
3. In the finished grid of `replay`, which round does person `k` finish in? How do you know that from the input?
4. How far does that last round get, and why does it stop there?
5. How many tickets are bought each second? So what is the answer a count of?
6. How many turns can someone ahead of `k` have before `k` is done?
7. How many can someone behind `k` have? Which round do they miss?
8. What if a person wants fewer tickets than that? Show `shares`, then step through it.
9. What does the time depend on now, and what did it depend on in the replay?

## Traps

- **Giving everyone the same limit.** Ask: "In the last round, does the person behind the target buy before or after them?" Let them run `after-k-trap`.
- **Adding only the tickets up to the target person.** Ask: "While the target person waits for the next turn, who is buying?" Let them run `ahead-finish-trap`.
- **Counting all the tickets of a person ahead who wants many.** Ask: "Is that person done when the target person is done?" Let them run `heavy-ahead`.
- **Forgetting that some people want few tickets.** Ask: "How many tickets does a person who wants one buy, however many rounds there are?" Let them run `heavy-front`.
- **Giving the target person the smaller limit.** Ask: "Does the target person miss any round?" Let them run `single-person`.

## Prerequisites

- One pass over an array with a running total.
- Taking the smaller of two numbers as a limit.
- A queue: join at the back, be served from the front.
