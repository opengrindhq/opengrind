def merges_needed(nums: list[int], target: int) -> int:
    # Fewest merges that leave every value using only the target's bits.
    merges = 0
    start = 0  # where the open piece begins
    cur = -1  # AND of the open piece; nothing joined yet, so all bits set
    for i, x in enumerate(nums):
        joined = cur & x
        extra = joined & ~target  # bits the target does not allow
        if extra == 0:
            merges += i - start  # this piece becomes one value
            start = i + 1
            cur = -1
        else:
            cur = joined
    # Values still open at the end join the piece before them, one merge each.
    still_open = len(nums) - start
    total = merges + still_open
    return total


def min_or_after_operations(nums: list[int], k: int) -> int:
    top = (1 << 30) - 1
    for target in range(top + 1):
        needed = merges_needed(nums, target)
        if needed <= k:
            return target
    return top
