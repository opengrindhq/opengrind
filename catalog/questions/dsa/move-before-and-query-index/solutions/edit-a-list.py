def move_and_read(values: list[int], queries: list[list[int]]) -> list[int]:
    arr = list(values)
    answers = []
    for query in queries:
        if query[0] == 1:
            arr.remove(query[1])
            arr.insert(arr.index(query[2]), query[1])
        else:
            answers.append(arr[query[1]])
    return answers
