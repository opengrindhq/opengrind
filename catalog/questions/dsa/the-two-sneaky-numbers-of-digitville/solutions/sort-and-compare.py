def get_sneaky_numbers(nums: list[int]) -> list[int]:
    ordered = sorted(nums)
    sneaky = []
    for i in range(len(ordered) - 1):
        if ordered[i] == ordered[i + 1]:
            sneaky.append(ordered[i])
    return sneaky
