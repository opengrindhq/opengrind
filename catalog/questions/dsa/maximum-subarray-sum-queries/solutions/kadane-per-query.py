def max_subarray_queries(arr: list[int], queries: list[list[int]]) -> list[int]:
    answers = []
    for l, r in queries:
        best = cur = arr[l]
        for i in range(l + 1, r + 1):
            cur = max(arr[i], cur + arr[i])
            best = max(best, cur)
        answers.append(best)
    return answers
