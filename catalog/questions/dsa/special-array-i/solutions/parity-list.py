def is_array_special(nums: list[int]) -> bool:
    parities = [value % 2 for value in nums]
    return all(parities[i] != parities[i + 1] for i in range(len(parities) - 1))
