## Split into four and recurse

You can't see the ships. All you can ask is whether a rectangle holds any, and a yes doesn't say where or how many.

The simplest plan is to ask about each point alone and count the times the answer is yes. It is correct, because a point holds at most one ship. But the largest rectangle has about a million points, and only 400 questions are allowed.

So we need one question to settle many points. A no does that: it rules out every point of the rectangle at once. Only a yes needs more work.

When a rectangle says yes, cut it into four smaller ones and ask about each. The parts must cover every point, and share none. Then their counts add up to the whole count. The picture below cuts the first example's rectangle this way.

<figure data-figure="four-parts"></figure>

Each part is the same task on a smaller rectangle, so the function calls itself on it. Two cases stop the calls:

- The rectangle says no. Its count is 0.
- The rectangle is a single point and says yes. Its count is 1.

Solving smaller copies of a problem and adding up their answers is called divide and conquer. The four parts are called quadrants.

The picture below walks the whole first example. Watch how many points each no crosses out. The two lower parts, 24 of the 42 points, are gone after three questions.

<figure data-figure="walk"></figure>

On this small rectangle, 21 questions replace 42. On the whole plane, an empty sea takes one question where asking about each point takes a million.

### Why every ship is counted once

A ship's point lies in exactly one of the four parts at every cut. So one path of cuts leads to it, ending at that single point, where it adds 1. A part that says no holds no ship, so skipping it loses nothing.

The middle column `mx` must belong to one side. The left parts end at `mx`, and the right parts start at `mx + 1`. Rows work the same way with `my`. A tempting cut leaves the middle line out of both sides. The picture below shows it on `midline-ship`, where the answer is 1.

<figure data-figure="skipped-line"></figure>

A rectangle one column wide has no right half: its right parts would start past their own end. Return 0 for those before asking, because `hasShips` doesn't accept such corners.

### Cost

Only rectangles that hold a ship are cut. Rectangles at the same level share no point, so 10 ships are in at most 10 of them. Each cut halves the sides, and ten cuts turn a side of 1,001 points into single points. The table below adds up the questions.

<figure data-figure="most-questions"></figure>

So 341 questions are always enough. For `k` ships and a longest side of `C` points, that is O(k × log C) questions, or one if there are no ships. The calls waiting on each other are one per level, so the space is O(log C).
