## Try every time from the latest down

A `?` can be any digit, but the digits are not free of each other. In `?4:5?`, a 1 in front would be the latest choice, and it gives 14, which this clock never shows.

The clock shows only 12 × 60 = 720 times. So start at `11:59`, the latest, and go back one minute at a time. Compare each time with the given one, character by character. A `?` matches any digit. The picture below does this for `??:4?`.

<figure data-figure="walk-back"></figure>

Stop at the first match. Every later time has already failed, so this one is the latest.

**Cost.** At most 720 times are tried, with five characters each. That limit never grows, so it is O(1) time and O(1) space. Still, `00:00` takes all 720 tries to write nothing new.

## Fill each question mark from the left, largest valid digit first

We don't have to search. An earlier character always counts for more: any time in hour 11 is later than every time in hour 10. So go from left to right. At each `?`, write the largest digit that still leaves a valid time.

The pictures draw every hour and minute in grids. Watch the white boxes that are not crossed: they still fit. The first digit picks the lowest row that has one. The second picks the last one in that row. The picture below fills `??:4?`.

<figure data-figure="both-open"></figure>

When the second hour digit is given, look at it before writing the first. A 1 works only beside a 0, a 1 or another `?`. Beside a 4, only 0 is left. The picture below fills `?4:5?`.

<figure data-figure="second-digit-given"></figure>

The second hour digit depends on the first in the same way. After a 1 it is 1, since the hours stop at 11. After a 0 it is 9, because 09 is a real hour.

The minutes are simpler. No minute is crossed out, whatever the hour, so an open first digit is 5 and an open last digit is 9. A digit that is given always stays as it is. The picture below fills `0?:??`.

<figure data-figure="zero-hour"></figure>

### Why it is correct

Each digit we write is the largest that some valid time still allows. A larger digit there would leave no valid time at all. A smaller one would make the time earlier, whatever came after it. So no valid time beats the one we build. This is a greedy choice.

### The traps

The first trap is to write 1 at the front every time. The picture below does that on `?4:5?`. The same mistake turns `?3:00` into `13:00`, when the answer is `03:00`.

<figure data-figure="always-one"></figure>

The second trap is to write 5 for both minute digits. Then `0?:??` gives `09:55`, but the clock goes on to `09:59`. Only the first minute digit stops at 5.

### Cost

There are four digits to check, once each, so it is O(1) time. The copy of the five characters is O(1) space. Both approaches are O(1), so the gain is small: four checks in place of up to 720 tries. The better reason to prefer this one is that it shows why each digit is right.
