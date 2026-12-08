def xor_queries(arr: list[int], queries: list[list[int]]) -> list[int]:
    answers = []
    for left, right in queries:
        value = 0
        for i in range(left, right + 1):
            value ^= arr[i]
        answers.append(value)
    return answers
