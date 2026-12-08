def count_distinct_integers(nums: list[int]) -> int:
    # Wrong on purpose: keeps each reversed number as text, so 10 becomes "01", which is not "1".
    seen: set[str] = set()
    for x in nums:
        seen.add(str(x))
        seen.add(str(x)[::-1])
    return len(seen)
