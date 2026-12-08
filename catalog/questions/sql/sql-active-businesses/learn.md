## Pattern

Comparing each row with the average of its own group, then counting the passing rows for each venue.

## Key insight

Each kind has its own average, so each count is compared only with the average of its own kind. Then count how many kinds pass for each venue, and keep the venues with more than one.

## Questions that lead there

1. In the example, what is the average bookings count, and which venues have a bookings count above it?
2. Venue 2 has a bookings count of 4 and a complaints count of 6. Is 6 above the complaints average? Is 4 above the bookings average?
3. Venues 3 and 4 both have a bookings count of 7. Is 7 above the bookings average, and what does the rule say about a count that equals it?
4. If you compared every count with the average of all counts together, which kinds would be mixed in, and would the answer change?
5. How could you attach each row's own kind average to that row, so each count is compared with one average?
6. After you keep only the rows above their kind averages, how would you count the qualifying kinds for each venue?
7. Which venues remain once you keep only those with more than one qualifying kind? What does a venue with exactly one look like?

## Traps

- **Comparing with one overall average.** They take one average over every count in the table. Ask: "Do bookings and events share an average in this table? What does that do to the comparison for the smaller kind?" Run `overall-average-skew`.
- **Counting a tie as above.** They use greater-or-equal, so a count equal to its kind average qualifies. Ask: "Is a count equal to its kind average strictly above that average?" Run `all-equal-values`.
- **Stopping at one kind.** They keep any venue that is above average on one kind. Ask: "How many kinds must a venue be above average on before it is returned?" Run `one-kind-only`.
- **Rounding the average.** They round each kind average to a whole number before comparing. Ask: "Is a count of 3 above an average of 2.5?" Run `fractional-average`.

## Prerequisites

- Aggregate functions such as AVG and COUNT.
- Joining a summary query back to the rows it describes.
- Filtering grouped results with HAVING.
