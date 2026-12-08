## Compare every pair

A record is suspicious for one of two reasons. Its amount is over 1000. Or another record has the same name, a different city, and a time within 60 minutes. Check both for every record, against every other record. Each check is a constant amount of work, so the time is O(n²). The extra space is O(n) for the split records.

At 1,000 records that is about a million checks, which is well within the limits. So this is a fine answer for these limits, even though a faster one exists.

## Group by name and slide a window

Only records with the same name can pair up. So group the records by name, and sort each group by time.

Inside one group, the records within 60 minutes of a given record are a run of neighbours. As the times go up, that run moves forward. Keep a count of cities inside the run. A record is suspicious if the run holds a city other than its own: the count of other cities is the run's size minus its own city's count.

Take the `ann` records from example 1, sorted by time: 10 in oslo, 70 in rome, 200 in oslo.

| Record | Window (records within 60 minutes of it) | Other cities in the window | Suspicious? |
|---|---|---|---|
| 10, oslo | 10 oslo, 70 rome | rome | yes |
| 70, rome | 10 oslo, 70 rome | oslo | yes |
| 200, oslo | 200 oslo | none | no |

Sorting costs O(n log n), and the window only moves forward, so the scan is O(n). The total is O(n log n) time and O(n) space.
