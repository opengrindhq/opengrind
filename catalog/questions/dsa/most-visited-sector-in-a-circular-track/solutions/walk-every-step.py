def most_visited(n: int, rounds: list[int]) -> list[int]:
    visits = [0] * (n + 1)
    current = rounds[0]
    visits[current] += 1
    for target in rounds[1:]:
        while current != target:
            current = current % n + 1
            visits[current] += 1
    top = max(visits)
    return [sector for sector in range(1, n + 1) if visits[sector] == top]
