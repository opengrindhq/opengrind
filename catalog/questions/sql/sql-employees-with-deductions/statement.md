A bakery tracks the shifts of its bakers. Each row of `bakers` is one baker. `name` is the baker's name, and it is not unique. `required_hours` is the number of whole hours that baker must work, and it is never NULL.

Each row of `shift_punches` is one shift. `clocked_in` and `clocked_out` hold the start and end of the shift as text such as '2026-03-02 06:00:00'. Neither is ever NULL, and `clocked_out` is never earlier than `clocked_in`. A baker can have many shifts, or none at all.

First, measure each shift in seconds, from `clocked_in` to `clocked_out`. Round each shift up to whole minutes on its own, before anything is added. A shift of 30 seconds counts as 1 minute. A shift of 61 seconds counts as 2 minutes. Then add up the rounded minutes of each baker's shifts. This total is the baker's worked minutes. A baker with no shifts has 0 worked minutes.

Return each baker whose worked minutes are less than the required time in minutes, which is `required_hours` multiplied by 60. A baker whose worked minutes equal the required minutes is not returned. A baker with no shifts is returned if the required minutes are more than 0.

## Output

Two columns: `baker_name`, the baker's name, and `worked_minutes`, the total described above. One row for each returned baker. The rows can come in any order. Two bakers with the same name give two rows.
