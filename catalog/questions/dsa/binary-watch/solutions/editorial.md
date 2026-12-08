## Choose the lights that are on

The watch has ten lights: four for the hour and six for the minute. Each set of lit lights gives one candidate time. Recursively choose exactly `turned_on` lights from the ten, add each chosen light's value to the hour or minute, and keep the result if the hour is under 12 and the minute under 60.

There are at most 2¹⁰ = 1,024 sets of lights, so this is fast here. Its cost grows with the number of lights, which is only ten.

## Count the lights in every time

Go through every real time: hours 0 to 11 and minutes 0 to 59, 720 readings in all. For each one, count the set bits of the hour and the set bits of the minute. If the total equals `turned_on`, the time is an answer. Print the minute with two digits and the hour without padding.

This is O(720) time, a fixed amount, and O(output) space. It is the same kind of work as the first approach, but it reads the answer directly from the time rather than building it from lights.

On `turned_on = 4`, the time 0:15 has minute 15, which is binary 1111. That is four set bits and the hour 0 adds none, so 0:15 is in the answer. The time 1:07 has one set bit in the hour and three in the minute, so it counts too. The time 3:03 has two set bits in the hour and two in the minute, which is four, so it counts as well. Each time is checked the same way.
