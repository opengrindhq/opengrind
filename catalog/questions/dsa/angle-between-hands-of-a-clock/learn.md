## Pattern

Angular distance on a circular dial with multiple independent rates.

## Key insight

The hands move continuously at constant rates from 12:00: the minute hand at 6 degrees per minute, and the hour hand at 30 degrees per hour plus 0.5 degrees per minute. Because the circle is 360 degrees, the smaller angle is min(diff, 360 - diff).

## Questions that lead there

1. How many degrees does each full rotation of the clock face contain?
2. At what speed in degrees per minute does the minute hand travel?
3. How far does the hour hand move during a single minute?
4. How do you convert 12:00 to an angle, and what happens at the boundary?
5. If the angle between two lines on a circle is 250 degrees, what is the smaller interior angle?

## Traps

- **Ignoring hour hand movement.** Forgetting that the hour hand advances 0.5 degrees per minute. Test: `half-past-six`.
- **Returning reflex angles.** Leaving an angle greater than 180 degrees without subtracting from 360. Test: `reflex-angle-trap`.
- **Zero angle at twelve.** Overlapping hands at 12:00 should yield an angle of 0. Test: `noon-midnight`.
- **Integer division.** Writing `minutes / 12` or `minutes / 2` with integers in C++ or Java drops the fraction, so 1:15 comes out wrong. Test: `quarter-past-one`.

## Prerequisites

- Clock arithmetic and angle conversions.
- Basic geometry on circles.
