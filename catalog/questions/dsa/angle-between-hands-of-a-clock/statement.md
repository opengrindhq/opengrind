A clock with a 12-hour face shows the time given by two integers, `hour` and `minutes`. Its two hands make two angles, one each way round the face. Return the smaller one, in degrees.

<figure data-figure="question"></figure>

Both hands turn at a steady speed. The hour hand moves on as the minutes pass, so at 3:30 it is halfway between the 3 and the 4. At `hour = 12` and `minutes = 0` both hands point straight up.

The answer is always between `0` and `180`, and it may hold a fraction. When the two angles are equal, return either. Any answer within `10^-5` of the exact value is correct.

## Constraints

- `1 <= hour <= 12`
- `0 <= minutes <= 59`
