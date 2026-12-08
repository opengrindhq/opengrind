def find_champion(n: int, edges: list[list[int]]) -> int:
    # Wrong on purpose: reads each edge backwards, so it looks for the team that never beats anyone.
    beats_someone = [False] * n
    for stronger, _ in edges:
        beats_someone[stronger] = True
    unbeaten = [team for team in range(n) if not beats_someone[team]]
    return unbeaten[0] if len(unbeaten) == 1 else -1
