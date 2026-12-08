def max_subarray_sum(nums):
    def best_run(values):
        best = current = values[0]
        for v in values[1:]:
            current = max(current + v, v)
            best = max(best, current)
        return best

    answer = best_run(nums)
    for x in set(nums):
        rest = [v for v in nums if v != x]
        if rest:
            answer = max(answer, best_run(rest))
    return answer
