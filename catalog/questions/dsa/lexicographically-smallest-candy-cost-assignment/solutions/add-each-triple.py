def candy_costs(m: int, triples: list[list[int]]) -> list[int]:
    count = [0] * (m + 1)  # index c is candy c, and index 0 stays unused
    for left, right, x in triples:
        for candy in range(left, right + 1):
            count[candy] += x
    # Most bought first, and the lower number first when two are bought equally often.
    order = sorted(range(1, m + 1), key=lambda candy: (-count[candy], candy))
    answer = [0] * m
    for cost, pick in enumerate(order, 1):
        times = count[pick]  # how often this candy is bought
        answer[pick - 1] = cost
    return answer
