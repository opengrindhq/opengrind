def get_sneaky_numbers(nums: list[int]) -> list[int]:
    ordered = sorted(nums)
    sneaky = []
    for i in range(1, len(ordered)):
        before = ordered[i - 1]
        value = ordered[i]
        if value == before:
            sneaky.append(value)
    return sneaky
