## Simulate every person

A door may be toggled many times, and only its last state matters. But no single person decides it: every toggle depends on the ones before.

The direct way is to do what the story says. Keep one character for each door, all `'0'` to begin with. For each person, start at their own number and step forward by that number. Flip every door you land on.

The picture below walks the first example, with 10 doors. Each step is one person. Watch how a door's column fills with its toggles. An orange cell is the last toggle its door gets.

<figure data-figure="every-person"></figure>

This is correct, because it makes every toggle in order.

Person 1 toggles `n` doors, person 2 about `n / 2`, person 3 about `n / 3`. Those add up to about `n × log n`, so the time is O(n log n). The string takes O(n) space. That is fast enough for 10,000 doors, but we can say which doors end open without making the toggles at all.

## Find the squares

Look down one column of that grid. Persons 1, 2, 5 and 10 toggle door 10. Those are the numbers that divide 10, its divisors. So a door is toggled once for each of its divisors.

Two toggles cancel. A door ends open exactly when it has an odd number of them.

Divisors come in pairs. Person 2 toggles door 10 because 2 × 5 = 10, and for the same reason person 5 toggles it too. The only divisor without a partner is one that multiplies by itself, as in 3 × 3 = 9.

The picture below puts every toggle in a multiplication grid. Each cell off the diagonal has a mirror cell with the same door in it. Watch the blue pairs cancel, and the green cells that are left.

<figure data-figure="mirror-pairs"></figure>

So the open doors are 1, 4 and 9: the perfect squares, numbers made by multiplying a whole number by itself. Start with all doors closed. Then open door 1 × 1, door 2 × 2, door 3 × 3, and stop when the square passes `n`.

### Why nothing is missed

A pair of different divisors adds two toggles, which leave the door as it was. A door that is a perfect square has exactly one divisor without a partner, so it ends open. Any other door has only full pairs, so it ends closed.

### Where it goes wrong

**Stopping one square early.** Door `n` may itself be a square. The picture below runs a loop that goes on only while the square is below `n`, with 16 doors.

<figure data-figure="one-short"></figure>

Door 16 stays closed, but it should end open. The test must be `<=`.

**Mixing up doors and positions.** Doors count from 1, and positions in the string count from 0. Door `d` is at position `d - 1`.

### Cost

Building a string of `n` characters takes O(n) time. The loop then opens only about `√n` doors, 100 of them for 10,000 doors. Beyond the output itself, it keeps two numbers, so the extra space is O(1).
