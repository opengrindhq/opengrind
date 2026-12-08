def subarray_medians(arr: list[int], starts: list[int], ends: list[int]) -> list[int]:
    # Wrong on purpose: takes position len // 2 as the middle, which is one place too low for odd lengths.
    answers = []
    for start, end in zip(starts, ends):
        part = sorted(arr[start - 1:end])
        answers.append(part[len(part) // 2 - 1])
    return answers
