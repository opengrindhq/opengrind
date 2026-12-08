def max_subarray_sum(nums):
    # Wrong on purpose: cuts the array at each copy of the value instead of joining the pieces.
    def best_run(values):
        best = current = values[0]
        for v in values[1:]:
            current = max(current + v, v)
            best = max(best, current)
        return best

    answer = best_run(nums)
    for x in set(nums):
        piece = []
        for v in nums:
            if v == x:
                if piece:
                    answer = max(answer, best_run(piece))
                piece = []
            else:
                piece.append(v)
        if piece:
            answer = max(answer, best_run(piece))
    return answer
