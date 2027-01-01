def _gcd(a: int, b: int) -> int:
    while b:
        a, b = b, a % b
    return a


def count_beautiful_pairs(nums: list[int]) -> int:
    leading_counts = [0] * 10
    total = 0
    for x in nums:
        last = x % 10
        added = 0
        for lead in range(1, 10):
            if leading_counts[lead] and _gcd(lead, last) == 1:
                added += leading_counts[lead]
        total += added
        leading = int(str(x)[0])
        leading_counts[leading] += 1
    return total
