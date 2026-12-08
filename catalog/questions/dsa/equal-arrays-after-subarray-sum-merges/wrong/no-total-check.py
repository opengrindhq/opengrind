def max_equal_length(a: list[int], b: list[int]) -> int:
    # Wrong on purpose: counts shared running totals without checking that the totals match.
    seen = set()
    total = 0
    for x in a:
        total += x
        seen.add(total)
    count = 0
    total = 0
    for y in b:
        total += y
        if total in seen:
            count += 1
    return count
