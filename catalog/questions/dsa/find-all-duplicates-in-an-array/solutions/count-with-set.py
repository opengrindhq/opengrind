def find_duplicates(nums: list[int]) -> list[int]:
    seen = set()
    result = []
    for x in nums:
        if x in seen:
            result.append(x)
        else:
            seen.add(x)
    return result
