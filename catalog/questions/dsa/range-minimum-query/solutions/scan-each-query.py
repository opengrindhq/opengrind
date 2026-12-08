def range_min(finish_times: list[int], queries: list[list[int]]) -> list[int]:
    answers = []
    for left, right in queries:
        best = finish_times[left]
        for i in range(left, right + 1):
            best = min(best, finish_times[i])
        answers.append(best)
    return answers
