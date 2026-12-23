A bike-share scheme keeps two tables.

Each row of `riders` is one rider, with a unique `rider_id`. Two riders can share a `rider_name`, and it is never NULL.

Each row of `rentals` is one bike rental, with a unique `rental_id`. The rider `rider_id` took the bike out on the day `rented_on`. A rider can have many rentals or none. `rider_id` is NULL when the bike was taken out without signing in. It can also be an id that no row of `riders` has. Neither kind of rental counts for any rider in the table.

Return the name of every rider who has never taken out a rental.

## Output

One column, `rider_name`, with one row for each of these riders. If two of them share a name, the name appears twice. The rows can come in any order.
