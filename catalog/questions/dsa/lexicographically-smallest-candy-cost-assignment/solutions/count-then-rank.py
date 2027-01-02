def candy_costs(m: int, triples: list[list[int]]) -> list[int]:
    # Index c is candy c, and index 0 stays unused. Slot m + 1 is for triples that end at candy m.
    diff = [0] * (m + 2)
    for left, right, x in triples:
        diff[left] += x
        after = right + 1  # the first candy past the triple
        diff[after] -= x
    count = [0] * (m + 1)
    total = 0
    for candy in range(1, m + 1):
        total += diff[candy]
        count[candy] = total
    # Most bought first, and the lower number first when two are bought equally often.
    order = sorted(range(1, m + 1), key=lambda candy: (-count[candy], candy))
    answer = [0] * m
    for cost, candy in enumerate(order, 1):
        answer[candy - 1] = cost
    return answer
