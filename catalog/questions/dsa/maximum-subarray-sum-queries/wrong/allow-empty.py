def max_subarray_queries(arr: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: Kadane that starts at zero, so an empty subarray counts.
    answers = []
    for l, r in queries:
        best = cur = 0
        for i in range(l, r + 1):
            cur = max(0, cur + arr[i])
            best = max(best, cur)
        answers.append(best)
    return answers
