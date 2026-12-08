def find_duplicates(nums: list[int]) -> list[int]:
    # Wrong on purpose: stops at the first repeat it finds.
    seen = set()
    for x in nums:
        if x in seen:
            return [x]
        seen.add(x)
    return []
