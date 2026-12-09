A hiking club shares cars to get members to the trailheads. Each row of `club_lifts` is one lift: one member drives and one member is given the lift.

- `lift_id` is unique.
- `driver_member` is the member at the wheel. It is never NULL.
- `passenger_member` is the member given the lift. It is never NULL.

A member can drive some lifts and be a passenger on others. A lift may have the same member as driver and passenger; count that lift as one of their passenger lifts too.

For every member who drove at least one lift, return their member id and the number of lifts in which they were the passenger. A member who drove but was never a passenger gets `0`. Members who never drove are not listed, even if they were passengers. Each driver appears exactly once. If there are no lifts, return no rows.

## Output

Two columns: `person_id`, the member's id, and `passenger_rides`, a whole number. Rows in any order.
