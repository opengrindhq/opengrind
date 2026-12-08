def count_distinct_integers(nums: list[int]) -> int:
    seen: set[int] = set()
    for x in nums:
        seen.add(x)
        seen.add(int(str(x)[::-1]))
    return len(seen)
