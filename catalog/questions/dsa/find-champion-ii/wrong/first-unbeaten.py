def find_champion(n: int, edges: list[list[int]]) -> int:
    # Wrong on purpose: returns the first unbeaten team without checking whether another one is also unbeaten.
    weaker_side = [False] * n
    for _, weaker in edges:
        weaker_side[weaker] = True
    for team in range(n):
        if not weaker_side[team]:
            return team
    return -1
