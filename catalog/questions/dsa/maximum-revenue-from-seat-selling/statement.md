There are several rows of seats. Row `i` starts with `vacant_seats[i]` empty seats.

Fans come up one at a time, and each one takes one empty seat from any row the club chooses. A fan pays the number of empty seats in that row just before they sit down. A row with 3 empty seats charges 3, and then has 2 left for the next fan.

Return the most money the club can collect from exactly `fans` fans.

## Constraints

- `1 <= vacant_seats.length <= 10^5`
- `0 <= vacant_seats[i] <= 10^4`
- `1 <= fans <= 10^5`
- `fans <= sum of vacant_seats`
