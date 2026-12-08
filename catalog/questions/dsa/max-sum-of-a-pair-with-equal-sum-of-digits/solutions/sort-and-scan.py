def maximum_sum(nums):
    first_of_sum = {}
    answer = -1
    for x in sorted(nums, reverse=True):
        s = sum(int(d) for d in str(x))
        if s in first_of_sum:
            answer = max(answer, first_of_sum[s] + x)
        else:
            first_of_sum[s] = x
    return answer
