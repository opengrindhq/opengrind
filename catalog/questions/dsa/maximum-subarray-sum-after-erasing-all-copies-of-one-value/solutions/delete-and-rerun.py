def best_run(values):
    best = current = values[0]
    for v in values[1:]:
        current = max(current + v, v)
        best = max(best, current)
    return best


def max_subarray_sum(nums):
    rest = nums
    answer = best_run(rest)
    for x in set(nums):
        rest = [v for v in nums if v != x]
        if rest:
            candidate = best_run(rest)
            answer = max(answer, candidate)
    return answer
