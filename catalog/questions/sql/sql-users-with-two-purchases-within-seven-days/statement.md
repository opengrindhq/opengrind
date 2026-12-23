Each row of `ferry_tickets` is one ferry ticket. `rider` is the name of the person who bought it, and the same name always means the same person. `bought_on` is the day they bought it, as text in the form 'YYYY-MM-DD'. `fare` is its price. No column is ever NULL. A rider can buy several tickets, even on the same day.

Return every rider who has two different tickets bought at most seven days apart. Exactly seven days counts. Two tickets bought on the same day are zero days apart, so they count too. A rider with only one ticket is never returned.

## Output

One column, `rider`. Each rider appears once, and the rows can come in any order. If no rider qualifies, the result is empty.
