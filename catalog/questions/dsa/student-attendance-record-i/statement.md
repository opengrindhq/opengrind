Each day of a school term, a student gets one letter in an attendance record:

- `A` means absent.
- `L` means late.
- `P` means present.

A student earns an attendance award when both of these hold:

- the student was absent on fewer than two days in total, and
- the student was never late three or more days in a row.

You are given the record as a string `s`, one letter per day in order.

<figure data-figure="question"></figure>

Return true if the student earns the award, and false otherwise.

## Constraints

- `1 <= s.length <= 1000`
- `s` contains only the letters `A`, `L` and `P`.
