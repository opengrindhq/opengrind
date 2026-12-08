A network address has four parts, written as whole numbers separated by dots, such as `192.168.0.1`. Each part is a number from 0 to 255. A part may not have leading zeros: `0` is allowed, but `01` and `00` are not.

Given a string `s` of digits, return every network address that can be made by placing three dots into `s`. Keep every digit in its order and do not drop any. Return the addresses in any order. If no address can be made, return an empty list.

## Constraints

- `1 <= s.length <= 20`
- `s` contains only the digits `0` to `9`
