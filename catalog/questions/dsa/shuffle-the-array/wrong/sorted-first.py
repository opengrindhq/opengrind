def shuffle(nums: list[int], n: int) -> list[int]:
    # Wrong on purpose: sorts the values first, which mixes up the two halves.
    values = sorted(nums)
    result = []
    for i in range(n):
        result.append(values[i])
        result.append(values[n + i])
    return result
