## Check every row

Walk through the rows from 1 to `n`. For each row, look at its reserved seats and add the groups it can still seat. A row can seat two groups only when seats 2 to 5 and seats 6 to 9 are both free. Otherwise it seats one group if any of the three sets is free, and none if all three are blocked.

This is correct, but it visits every row. With a billion rows, that's far too many steps. O(n) time, O(k) space, where `k` is the number of reservations.

## Count only the rows with reservations

Most rows have no reservations at all, and an empty row always seats two groups. So there's no need to visit them one by one. Count them in bulk: `2 * (n - r)`, where `r` is the number of distinct rows with a reservation.

For each of the `r` rows that has reservations, combine its reserved seats into one bitmask and check the three sets against it. A set is free when its bits don't overlap the reserved bits.

Take the first example, `n = 3` with reservations `[2, 1]`, `[3, 4]`, `[3, 8]`. Row 1 is empty, so it seats 2. Row 2 has only seat 1 taken, which is in no set, so it seats 2. Row 3 has seats 4 and 8 taken. Seat 4 blocks seats 2 to 5 and 4 to 7, and seat 8 blocks seats 6 to 9. No set is free, so it seats 0. Total: 4.

O(k) time, where `k` is the number of reservations, and O(k) space to hold the rows. The row count `n` never costs anything, which is what makes it fast for a billion rows.
