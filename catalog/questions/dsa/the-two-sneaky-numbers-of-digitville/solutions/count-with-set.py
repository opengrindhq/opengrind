def get_sneaky_numbers(nums: list[int]) -> list[int]:
    seen = set()
    sneaky = []
    for value in nums:
        if value in seen:
            sneaky.append(value)
        else:
            seen.add(value)
    return sneaky
