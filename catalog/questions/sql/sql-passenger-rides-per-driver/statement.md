A hiking club shares cars to get members to the trailheads. Each row of `club_lifts` is one lift, with one driver and one passenger.

- `lift_id` is unique.
- `driver_member` is the id of the member who drove.
- `passenger_member` is the id of the member given the lift. It can be the same member as the driver, and that lift still counts as one of their passenger lifts.

No column is NULL.

For every member who drove at least one lift, return their id and the number of lifts in which they were the passenger. A driver who was never a passenger gets `0`. Members who never drove are not listed. Each driver appears once.

If there are no lifts, return no rows.

## Output

Two columns: `person_id`, the member's id, and `passenger_rides`, a whole number. Rows in any order.
