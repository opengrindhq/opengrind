def find_k_distant_indices(nums: list[int], key: int, k: int) -> list[int]:
    # Wrong on purpose: marks only the positions from each key onward, never the ones before it.
    n = len(nums)
    marked = set()
    for j in range(n):
        if nums[j] == key:
            for i in range(j, min(n, j + k + 1)):
                marked.add(i)
    return sorted(marked)
