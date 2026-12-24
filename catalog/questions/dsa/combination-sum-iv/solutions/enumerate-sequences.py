import sys


def combination_sum4(nums: list[int], target: int) -> int:
    # A 1 in nums makes the recursion target calls deep; raise the limit if needed, never lower it.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), target + 100))

    def count(remaining: int) -> int:
        # The number of sequences that add up to `remaining`.
        if remaining == 0:
            whole = 1  # nothing left to add: one whole sequence
            return whole
        ways = 0
        for x in nums:
            if x <= remaining:
                ways += count(remaining - x)  # x goes first, the rest makes what is left
        return ways

    total = count(target)
    return total
