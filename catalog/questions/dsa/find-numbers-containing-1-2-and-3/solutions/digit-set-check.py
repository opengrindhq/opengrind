def find_numbers(nums: list[int]) -> list[int]:
    found = set()
    for n in nums:
        digits = set(str(n))
        missing = [d for d in '123' if d not in digits]
        if not missing:
            found.add(n)
    answer = sorted(found)
    return answer
