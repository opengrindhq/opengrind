def range_min(finish_times: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: the scan stops one short, so the right end is never read.
    answers = []
    for left, right in queries:
        best = finish_times[left]
        for i in range(left + 1, right):
            best = min(best, finish_times[i])
        answers.append(best)
    return answers
