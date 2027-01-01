def maximum_subarray_xor(nums: list[int], queries: list[list[int]]) -> list[int]:
    n = len(nums)
    # Group the queries by their left end, so one pass from the right answers them all.
    asked = [[] for _ in range(n)]
    for i, (left, right) in enumerate(queries):
        asked[left].append((right, i))
    answer = [0] * len(queries)
    score_below = [0] * n  # score_below[r] is the score of nums[lo+1..r]
    best_below = [0] * n  # best_below[r] is the best score of any subarray inside nums[lo+1..r]
    for lo in range(n - 1, -1, -1):
        score = [0] * n
        score[lo] = nums[lo]
        for hi in range(lo + 1, n):
            without_last = score[hi - 1]
            without_first = score_below[hi]
            score[hi] = without_last ^ without_first
        best = [0] * n
        starts_here = 0  # the best score of a subarray that starts at lo and ends by hi
        for hi in range(lo, n):
            starts_here = max(starts_here, score[hi])
            starts_later = best_below[hi]
            best[hi] = max(starts_here, starts_later)
        for right, i in asked[lo]:
            answer[i] = best[right]
        score_below, best_below = score, best
    return answer
