def find_champion(n: int, edges: list[list[int]]) -> int:
    # Wrong on purpose: marks the stronger team of each edge, so it looks for the team that never beats anyone.
    beaten = [False] * n
    for stronger, weaker in edges:
        beaten[stronger] = True
    unbeaten = -1
    count = 0
    for team in range(n):
        if not beaten[team]:
            count += 1
            unbeaten = team
    return unbeaten if count == 1 else -1
