def find_champion(n: int, edges: list[list[int]]) -> int:
    # Wrong on purpose: returns the first unbeaten team without checking whether another one is also unbeaten.
    beaten = [False] * n
    for stronger, weaker in edges:
        beaten[weaker] = True
    for team in range(n):
        if not beaten[team]:
            return team
    return -1
