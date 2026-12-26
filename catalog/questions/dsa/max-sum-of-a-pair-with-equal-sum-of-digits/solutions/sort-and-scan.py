def maximum_sum(nums):
    ordered = sorted(nums, reverse=True)
    first_of_sum = {}
    answer = -1
    for x in ordered:
        s = sum(int(d) for d in str(x))
        if s in first_of_sum:
            largest = first_of_sum[s]  # the first number seen with this sum is its largest
            total = largest + x
            answer = max(answer, total)
        else:
            first_of_sum[s] = x
    return answer
