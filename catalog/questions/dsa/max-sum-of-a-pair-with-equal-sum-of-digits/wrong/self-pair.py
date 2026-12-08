def maximum_sum(nums):
    best = {}
    answer = -1
    for x in nums:
        s = sum(int(d) for d in str(x))
        best[s] = max(best.get(s, x), x)
        answer = max(answer, best[s] + x)
    return answer
