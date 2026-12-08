A bike-share scheme keeps two tables. Each row of `riders` is one rider, and `rider_name` is never NULL. Two riders can share a name. Each row of `rentals` is one bike rental. `rider_id` says which rider took the bike. It is NULL when the bike was taken out without signing in, and such a rental belongs to nobody. `rented_on` is the day of the rental, as text such as '2026-03-01'.

Return the `rider_name` of every rider who has never taken out a rental. A rider with no rentals at all counts. A rental with no rider does not count against any rider.

## Output

One column, `rider_name`, with one row for each rider who has never taken out a rental. Each rider gives one row, even when two riders share a name. The rows can come in any order.
