def maximum_sum(nums):
    first = {}
    answer = -1
    for x in nums:
        s = sum(int(d) for d in str(x))
        if s in first:
            answer = max(answer, first[s] + x)
        else:
            first[s] = x
    return answer
