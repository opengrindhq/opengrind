A clock time is written as `hh:mm`: two digits for the hour, a colon, then two digits for the minute. Some of the digits are hidden and shown as `?`. Replace every hidden digit with a digit from 0 to 9 so that the result is a real clock time, and make it the latest one you can.

A clock time is real when its hour runs from 00 to 23 and its minute runs from 00 to 59. The input always allows at least one real time.

Return the latest real time you can make. Keep the colon and the two-digit format.

## Constraints

- `time` has exactly five characters, in the form `hh:mm`.
- Each character is a digit or `?`, except the colon in the middle, which stays as it is.
- At least one real time can be made from `time`.
