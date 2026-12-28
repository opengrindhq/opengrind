def subarray_medians(arr: list[int], starts: list[int], ends: list[int]) -> list[int]:
    answers = []
    for start, end in zip(starts, ends):
        part = sorted(arr[start - 1:end])
        k = (len(part) + 1) // 2
        median = part[k - 1]
        answers.append(median)
    return answers
