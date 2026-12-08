def move_and_read(values: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: the target's index is taken before the moved value is removed.
    arr = list(values)
    answers = []
    for query in queries:
        if query[0] == 1:
            target = arr.index(query[2])
            arr.remove(query[1])
            arr.insert(target, query[1])
        else:
            answers.append(arr[query[1]])
    return answers
