from itertools import accumulate


def ways_to_partition(nums: list[int], k: int) -> int:
    n = len(nums)

    def working_splits(sums: list[int]) -> list[int]:
        # sums[p] is the sum of the first p elements, so sums[n] is the total.
        return [p for p in range(1, n) if 2 * sums[p] == sums[n]]

    before = list(accumulate(nums, initial=0))
    working = working_splits(before)
    best = len(working)
    for i in range(n):
        changed = nums[:]
        changed[i] = k
        after = list(accumulate(changed, initial=0))
        working = working_splits(after)
        best = max(best, len(working))
    return best
