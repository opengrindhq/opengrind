def count_distinct_integers(nums: list[int]) -> int:
    seen: set[int] = set()
    for x in nums:
        seen.add(x)
        # Take digits off the end of x and build the reverse as a number, so leading zeros never appear.
        rest = x
        reversed_x = 0
        while rest > 0:
            digit = rest % 10
            reversed_x = reversed_x * 10 + digit
            rest //= 10
        seen.add(reversed_x)
    return len(seen)
