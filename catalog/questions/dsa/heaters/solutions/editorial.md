## Scan every heater for every house

For each house, measure the distance to every heater and keep the smallest. Then take the largest of those smallest distances over all houses. That is the radius, because every house must be warm and no smaller radius reaches the worst house.

This is correct, but it compares every house with every heater. With 30,000 of each, that is about a billion comparisons: O(n · m) time, O(1) space.

## Sort the heaters and look up each house

Sort the heaters first. Now for a house, the nearest heater is one of two neighbours: the first heater at or past the house, or the heater just before it. Find the spot where the house would sit in the sorted heaters with a binary search. Measure the distance to those two neighbours, and keep the smaller. A house past every heater uses only the last heater, and a house before every heater uses only the first.

The radius is the largest of these nearest distances over all houses.

Take example 1, `houses = [1, 6, 9]` and `heaters = [8, 3]`. Sorted, the heaters are 3 and 8. House 1 sits before 3, so its nearest distance is 2. House 6 sits between 3 and 8, so its nearest distance is min(3, 2) = 2. House 9 sits past 8, so its distance is 1. The largest is 2.

The sort costs O(m log m), and each house costs one binary search, O(log m). The total is O((n + m) log m) time, and the sorted copy takes O(m) space.
