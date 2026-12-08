def parity_labels_sorted(nums: list[int]) -> list[int]:
    zeros = sum(1 for x in nums if x % 2 == 0)
    return [0] * zeros + [1] * (len(nums) - zeros)
