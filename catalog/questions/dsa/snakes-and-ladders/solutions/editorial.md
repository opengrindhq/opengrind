## Search the squares in rounds of rolls

Rolling the highest number each time is not always best. A roll of 1 may land on a ladder, and a snake may be worth taking.

The simplest way is to try every sequence of rolls. Each roll has up to six outcomes, so `k` rolls make up to 6^k sequences. Ten rolls already make about 60 million. Most of them stand on the same few squares again and again.

What matters is only the square you stand on and how many rolls it took. There are at most 400 squares.

### Find a square on the board

The board counts from the bottom left, but the input lists the top row first. The rows also change direction.

Square `s` is `(s - 1) // n` rows up from the bottom, and `(s - 1) % n` steps along that row. If the row count is odd, the row runs right to left, so flip the column.

The picture below looks up every square after the first in the fourth example. Watch the marked cell go right, then left, then right again.

<figure data-figure="numbering"></figure>

### Take squares in order of rolls

Every roll costs the same: one. So if we visit squares in order of how many rolls they take, the first visit to a square is by the fewest rolls.

Keep a queue, a line where squares join at the back and leave from the front. It starts with square 1, at 0 rolls. Take the front square off and try each roll from it. If the roll lands on a snake or a ladder, go to its other end. If the square you end on has no number yet, give it one more roll and add it to the back. This is breadth-first search.

The picture below runs it on the first example. Watch the numbers under the queue: they never go down.

<figure data-figure="rounds"></figure>

### Why it's correct

The queue starts with one square at 0 rolls. A square at `k` rolls only adds squares at `k + 1`, and they go to the back. So squares come off in order of their rolls.

The first square to reach a new one therefore gives it the smallest number it can have. When square n² comes off, its number is the answer. If the queue runs out first, every square you can reach has been tried, so the answer is -1.

### Traps

Take one jump per roll. In the fourth example, the ladder ends on a square that starts a snake. Following both would bring every roll back to square 1 and return -1. The picture below stays put, and finds 2.

<figure data-figure="one-jump"></figure>

Test `chained-jumps` catches the same mistake.

A snake or a ladder is not a choice. On test `optional-jumps`, staying on a square that holds a snake gives 2 rolls, but the answer is 3.

Number the square you end on, not the one the roll lands on. A plain roll onto a square that starts a snake sends you away, so that square must not count as reached. A ladder may still end there later, and then you stand on it.

### Cost

There are n² squares. Each joins the queue at most once, and tries at most six rolls when it comes off. So the time is O(n²). The numbers and the queue hold at most n² squares each, so the space is O(n²).
