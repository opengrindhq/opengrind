A ferry company sells one ticket for each trip. Each row of `ferry_tickets` is one ticket. `rider` is the name of the person who bought it, as text. `bought_on` is the day of purchase, as text in the form 'YYYY-MM-DD'. `fare` is what the ticket cost. Neither `rider` nor `bought_on` is ever NULL. A rider can buy many tickets. Riders are identified by their `rider` text.

Return the name of every rider who has two different tickets whose purchase days are at most seven days apart. The gap is counted in calendar days, and a gap of exactly seven days counts. Two tickets bought on the same day are zero days apart, so they count too. A ticket is never paired with itself, so a rider with only one ticket is not returned.

Each rider appears once, however many qualifying pairs they have. If the table is empty, nothing is returned.

## Output

One column, `rider`, with one row for each rider who qualifies. Each rider appears once. The rows can come in any order.
