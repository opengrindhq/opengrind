## Try every face for every die

Every die adds something to the total, but we don't know which faces work together. A big face on one die leaves less for the others.

So roll one die at a time and try every face. After one die, the same question remains: make a smaller total with one die fewer. Once every die is rolled, we have found one way if nothing is left to make, and none otherwise.

The picture below runs the second example, three dice with two faces and a target of 4. Each line is a face rolled. Watch for the orange boxes.

<figure data-figure="every-roll"></figure>

This is correct, because every roll is one path from the top to the bottom. But both orange boxes ask how to make 1 with one die, and each works it out from scratch. With more dice, almost all the work is repeats like that.

Each of the `n` dice tries up to `k` faces, so the time is O(k^n). For 30 dice with 30 faces that is hopeless. The space is O(n), for the calls waiting on each other.

## Table of ways for each number of dice and total

How the earlier dice reached their total doesn't matter. Only the number of dice and the total do. So we can work out each pair once and keep it.

Let a box hold the number of ways `d` dice can total `s`. The last die shows some face, and the dice before it made the rest, `s - face`. So the box is a sum over the row above, with one box for each face that fits.

The picture below fills the table for the fourth example, two dice with three faces and a target of 5. Watch the blue boxes: they are the totals one face away.

<figure data-figure="table"></figure>

Nothing is missed, because every roll has a last die, and we add up all its faces. Nothing is counted twice, because two rolls with different last faces are different rolls. Filling a table from smaller answers like this is called dynamic programming.

Everything starts from one box: no dice make a total of 0 in one way. Leave that at 0 and every count stays 0.

There are about `n × target` boxes, and each adds up to `k` others. That is O(n × target × k) time and O(n × target) space.

## Window sum over the previous row

The blue boxes always sit side by side. Move one total to the right, and one box joins them while at most one leaves. We were adding almost the same boxes again each time.

Instead, make one pass over the row and keep running totals, called prefix sums. `prefix[i]` is the sum of the first `i` boxes. The blue boxes run from `low` to `s - 1`, so their sum is `prefix[s] - prefix[low]`.

The picture below runs the same example. Watch the last step: the orange boxes are too far back for any face, so their sum comes off.

<figure data-figure="window"></figure>

The result is the same sum as before, so it is correct for the same reason. Two details break it easily:

- **The start of the window.** `low` is `s - k`, but never below 0. A total smaller than `k` simply has fewer boxes behind it.
- **The modulo.** The running totals are kept modulo 1,000,000,007, so the one we take off can be the bigger number. Python's `%` still gives a positive result. In C++, Java and JavaScript, add the modulus before taking the remainder.

Each die takes one pass for the running totals and one for the new row. That is O(n × target) time. Only the last row is needed to build the next, so the space is O(target).
