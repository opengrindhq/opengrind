import sys


def max_alternating_sum(nums: list[int]) -> int:
    # Picking every number makes the calls len(nums) deep; raise the limit if needed, never lower it.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), len(nums) + 100))

    def choose(last, sign, score):
        # The best score reachable from this choice, whose last pick was nums[last] (-1 for no picks).
        best = score  # stop here, with no more picks
        for i in range(last + 1, len(nums)):
            picked = sign * nums[i]  # added when sign is 1, taken away when it is -1
            best = max(best, choose(i, -sign, score + picked))
        return best

    return choose(-1, 1, 0)
