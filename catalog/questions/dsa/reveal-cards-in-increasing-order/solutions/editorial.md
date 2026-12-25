## Reveal with a plain list

The cards must come up smallest first, but every turn also sends a card to the bottom. So the sorted deck doesn't work. With `1, 2, 3`, card 1 comes up, 2 moves to the bottom, and 3 comes up before 2.

Look at what a turn does. It takes the top card and moves the next one. It never reads the number on a card. So which position comes up on which turn depends only on how many cards there are.

That means we can play the routine before we have placed a single card. Number the positions from 0, at the top, and play it on those numbers. The picture below does this for a deck of five. Watch the first column: it collects the positions in the order they come up.

<figure data-figure="turn-order"></figure>

The first position to come up must hold the smallest card. The second must hold the next smallest, and so on. So sort the cards and give them out in that order, one each turn.

The simplest code keeps the positions in a plain list. Each turn removes the first position and gives it the next card. Then it removes the new first position and adds it at the end.

### Cost

Removing the first item of a list makes every later item slide one place forward. With 1,000 cards, that is about a million slides. The time is O(n²), and the space is O(n) for the positions and the answer.

## Reveal positions with a queue

The slides do nothing useful. We only take from the front and add at the back, and a queue does both in constant time. A queue is a line where the first in is the first out.

The rest stays the same. The picture below deals the five cards of the third example. Blue links the card, the front position and the place the card goes in the deck. Orange is the position sent to the back.

<figure data-figure="deal"></figure>

Position 1 is sent to the back three times, so its card comes up last. That is why the largest card, 10, sits second from the top.

### Why it works

The queue makes the same moves as the real deck, so its front is always the position that comes up next. We give that position the smallest card left. When the routine is played on the finished deck, the cards come up in the order we dealt them, smallest first. Each position's card is forced, so no other order works.

Take care which way round the turn order is read. It says that turn `k` turns up position `order[k]`, so the card goes to `answer[order[k]]`. Writing `answer[k] = sorted_deck[order[k]]` passes every deck of up to four cards. It fails on `[5, 4, 3, 2, 1]`, where it returns `[1, 3, 5, 4, 2]` instead of `[1, 5, 2, 4, 3]`.

### Cost

Sorting takes O(n log n) time. Each turn then does a fixed amount of work, so the dealing is O(n), and the total is O(n log n). The queue, the sorted cards and the answer take O(n) space.
