A bakery wants to find the bakers who worked less time than they had to.

Each row of `bakers` is one baker. `name` is the baker's name, and two bakers can share one. `required_hours` is the whole number of hours the baker must work. It can be 0.

Each row of `shift_punches` is one shift, and `baker_id` says whose it was. `clocked_in` and `clocked_out` are the start and end of the shift, stored as text such as '2026-03-02 06:00:00'. A shift never ends before it starts. A baker can have many shifts, or none. No column in either table is ever NULL.

A baker's worked minutes are counted like this:

1. Take the length of each shift in seconds.
2. Round each shift up to whole minutes, on its own. A shift of 30 seconds counts as 1 minute, and a shift of 61 seconds as 2.
3. Add up the baker's rounded minutes. A baker with no shifts has 0.

Return every baker whose worked minutes are less than `required_hours` times 60. A baker who worked exactly that many minutes is not returned.

## Output

Two columns: `baker_name`, the baker's name, and `worked_minutes`, the total above. One row for each returned baker, in any order. Two returned bakers with the same name give two rows.
