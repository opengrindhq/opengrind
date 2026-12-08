## Check every empty seat against every person

For each empty seat, scan the whole row for the nearest person, and record how far away that person is. Keep the largest of these distances.

This is correct. It is quadratic: for a row of 20,000 seats it looks at about 400 million pairs of seats in the worst case. The time is O(n²), and the space is O(1).

## Look at the people and the gaps between them

Only the people's positions matter. Take the first person and the last one. The seats before the first person have one person nearby, so the best of them is the very first seat, and its distance is the first person's position. The seats after the last person give the distance from the last person to the last seat.

Between two neighbouring people, the best seat is halfway between them. A seat at distance `d` from the left person is `gap - d` from the right one, where `gap` is the distance between the two people. The best value of `d` is `gap // 2`, rounded down.

Walk through `0, 1, 0, 0, 0, 1, 0, 0`. The people are at positions 1 and 5. The seat before the first person gives 1. The seats after the last person give `8 - 1 - 5 = 2`. The gap from 1 to 5 gives `4 // 2 = 2`. The largest is 2, so the answer is 2.

The time is O(n), with a list of the people positions, so the space is O(n).
