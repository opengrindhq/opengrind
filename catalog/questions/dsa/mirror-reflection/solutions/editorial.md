The beam keeps turning at mirrors, and its path soon looks like a tangle. It is hard to see which corner it is heading for.

## Walk the beam to the first corner

Following every turn means tracking a position and two directions. There is a simpler way to look at it.

When the beam meets a wall, copy the room on the other side of that wall, flipped over like a page. The reflected beam in the real room and a straight beam in the copy are mirror images. So let the beam run straight on, and copy the room each time instead. This trick is called unfolding.

A straight beam is easy to follow. Every trip across one room climbs the same `q`. After `across` trips, the beam is at height `across * q`. It is on a corner when that height is a whole number of rooms, a multiple of `p`.

The picture below walks `p = 4`, `q = 3`. Watch the two dots land at the same moment, on the same corner.

<figure data-figure="copied-rooms"></figure>

The two counts name the corner. Each trip ends on the other side of the room, so an odd number of trips ends on the east wall and an even number on the west. Heights work the same way: an odd number of rooms up is the north wall, an even number the south.

- Odd trips, even rooms up: south-east, receptor 0.
- Odd trips, odd rooms up: north-east, receptor 1.
- Even trips, odd rooms up: north-west, receptor 2.

Even and even would be the start corner. The beam can't get there first. If both counts were even, half of each would already be a corner.

The walk ends by trip `p` at the latest, because `p * q` is a multiple of `p`. That is O(p) time, with O(1) space.

## Divide out the common factor, then check parity

The walk only looks for the first trip that ends a whole number of rooms up. Arithmetic can name that trip at once.

Find the largest number that divides both `p` and `q`, their greatest common divisor. Measure everything in pieces of that size. A room is then `p / common` pieces high, and a trip climbs `q / common` pieces. These two numbers share no factor. So the climb is a whole number of rooms only when the number of trips is a multiple of `p / common`.

The first corner therefore comes after `p / common` trips, and `q / common` rooms up. The picture below finds the piece for `p = 6`, `q = 4`, then counts with it.

<figure data-figure="shared-factor"></figure>

The first two steps are Euclid's algorithm. It divides the larger number by the smaller and keeps the leftover, until nothing is left over.

The division matters before you look at odd and even. In this room `p` is 6, an even number. Reading that directly says the beam ends on the west wall, at receptor 2. But the beam makes 3 trips, not 6, and ends on the east wall. The test `reduced-trap` catches this mistake.

Euclid's algorithm takes O(log p) steps, and the rest is constant work. So the time is O(log p), with O(1) space.
