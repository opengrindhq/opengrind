def count_distinct_integers(nums: list[int]) -> int:
    full = list(nums)
    for x in nums:
        rest = x
        reversed_x = 0
        while rest > 0:
            digit = rest % 10
            shifted = reversed_x * 10  # make room for one more digit
            reversed_x = shifted + digit
            rest //= 10
        full.append(reversed_x)

    count = 0
    for i in range(len(full)):
        # Look for an equal value before position i. Only the first copy of a value is counted.
        j = 0
        while j < i and full[j] != full[i]:
            j += 1
        if j == i:
            count += 1
    return count
