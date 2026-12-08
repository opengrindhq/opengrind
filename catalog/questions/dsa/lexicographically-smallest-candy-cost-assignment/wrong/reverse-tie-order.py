def candy_costs(m: int, triples: list[list[int]]) -> list[int]:
    # Wrong on purpose: ties in purchase count are broken by the higher candy number first.
    diff = [0] * (m + 2)
    for left, right, x in triples:
        diff[left] += x
        diff[right + 1] -= x
    count = []
    running = 0
    for i in range(1, m + 1):
        running += diff[i]
        count.append(running)
    order = sorted(range(m), key=lambda i: (count[i], i), reverse=True)
    answer = [0] * m
    for rank, i in enumerate(order):
        answer[i] = rank + 1
    return answer
