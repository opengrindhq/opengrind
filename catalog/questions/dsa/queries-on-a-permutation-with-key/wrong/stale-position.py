def process_queries(queries: list[int], m: int) -> list[int]:
    # Wrong on purpose: a value's slot is never updated after it moves to the front.
    q = len(queries)
    size = m + q
    tree = [0] * (size + 1)

    def add(index: int, delta: int) -> None:
        i = index + 1
        while i <= size:
            tree[i] += delta
            i += i & -i

    def count_before(index: int) -> int:
        total = 0
        i = index
        while i > 0:
            total += tree[i]
            i -= i & -i
        return total

    slot = [0] * (m + 1)
    for v in range(1, m + 1):
        slot[v] = q + v - 1
        add(slot[v], 1)
    front = q - 1
    answers = []
    for v in queries:
        s = slot[v]
        position = count_before(s)
        answers.append(position)
        add(s, -1)
        add(front, 1)
        front -= 1
    return answers
