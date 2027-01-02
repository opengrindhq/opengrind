from itertools import combinations


def find_k_or(nums: list[int], k: int) -> int:
    result = 0
    for group in combinations(range(len(nums)), k):  # k positions, left to right
        common = nums[group[0]]
        for i in group:
            common &= nums[i]  # keeps only the bits every member has
        result |= common
    return result
