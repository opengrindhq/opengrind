You are given two integers representing a time on an analog 12-hour dial: `hour` and `minutes`.

Both hands move continuously: the hour hand creeps forward as the minutes pass, so at 3:30 it sits halfway between the 3 and the 4. At `hour = 12` and `minutes = 0` both hands point straight up.

Compute and return the measure of the smaller angle, in degrees, separated by the hour and minute hands. It is always between `0` and `180`.

Any answer within `10^-5` of the exact value is considered correct.

## Constraints

- `1 <= hour <= 12`
- `0 <= minutes <= 59`
