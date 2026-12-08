from itertools import accumulate
from operator import xor


def maximum_subarray_xor(nums: list[int], queries: list[list[int]]) -> list[int]:
    n = len(nums)
    # Group the queries by their left end, so one pass from the right answers them all.
    asked = [[] for _ in range(n)]
    for i, (lo, hi) in enumerate(queries):
        asked[lo].append((hi, i))
    answer = [0] * len(queries)
    score_below = [0] * n  # score_below[r] is the score of nums[lo+1..r] for the row just finished
    best_below = [0] * n  # best_below[r] is the best score of any subarray inside nums[lo+1..r]
    for lo in range(n - 1, -1, -1):
        # score[r] = score[r-1] XOR score_below[r], so the whole row is one running XOR.
        score = [0] * lo + list(accumulate([nums[lo]] + score_below[lo + 1:], xor))
        # The best inside nums[lo..r] is the best inside nums[lo+1..r], or a prefix that starts at lo.
        best = [0] * lo + list(map(max, accumulate(score[lo:], max), best_below[lo:]))
        for hi, i in asked[lo]:
            answer[i] = best[hi]
        score_below, best_below = score, best
    return answer
