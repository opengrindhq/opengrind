You are given a string `digits` and an integer `base`. The string is a number written in that base. Each character is `0` to `9` or `A` to `F`, where `A` is 10, `B` is 11, up to `F` for 15, in any base.

A character can only be used when its value is smaller than `base`. If every character is usable, return the number's decimal value, the ordinary base 10 value. If any character is not usable, return -1.

## Constraints

- `1 <= base <= 16`
- `digits` has between 1 and 100000 characters, and each character is `0` to `9` or `A` to `F`
- Whenever `digits` can be read in `base`, its decimal value is between 1 and 1,000,000,000
