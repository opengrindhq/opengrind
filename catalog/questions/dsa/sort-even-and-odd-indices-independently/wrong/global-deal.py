def sort_even_odd(nums: list[int]) -> list[int]:
    # Wrong on purpose: sorts every value together, then deals the halves out to the positions.
    ordered = sorted(nums)
    half = (len(nums) + 1) // 2
    evens = ordered[:half]
    odds = ordered[half:][::-1]

    result = [0] * len(nums)
    for i in range(len(nums)):
        k = i // 2
        result[i] = evens[k] if i % 2 == 0 else odds[k]
    return result
