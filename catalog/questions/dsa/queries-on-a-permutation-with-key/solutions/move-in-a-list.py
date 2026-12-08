def process_queries(queries: list[int], m: int) -> list[int]:
    order = list(range(1, m + 1))
    answers = []
    for v in queries:
        i = order.index(v)
        answers.append(i)
        order.pop(i)
        order.insert(0, v)
    return answers
