def partition_array(nums: list[int], k: int) -> int:
    groups = 0
    start = None
    for x in sorted(nums):
        if start is None or x - start > k:
            groups += 1
            start = x
    return groups
