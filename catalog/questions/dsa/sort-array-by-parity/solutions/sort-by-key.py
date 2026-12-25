def sort_array_by_parity(nums: list[int]) -> list[int]:
    keyed = []
    for num in nums:
        key = num % 2  # 0 for even, 1 for odd
        keyed.append((key, num))
    by_key = sorted(keyed, key=lambda pair: pair[0])
    return [num for _, num in by_key]
