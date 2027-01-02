def maximum_segment_sum(nums: list[int], remove_queries: list[int]) -> list[int]:
    n = len(nums)
    removed = [False] * n
    sums = [0] * n  # the running sum at each position
    answer = []
    for index in remove_queries:
        removed[index] = True
        best = run = 0
        for k in range(n):
            if removed[k]:
                run = 0  # a gap ends the segment
            else:
                run += nums[k]
            sums[k] = run
            best = max(best, run)
        answer.append(best)
    return answer
