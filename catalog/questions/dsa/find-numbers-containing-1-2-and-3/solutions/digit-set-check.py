def find_numbers(nums: list[int]) -> list[int]:
    found = set()
    for n in nums:
        digits = set(str(n))
        if {'1', '2', '3'} <= digits:
            found.add(n)
    return sorted(found)
