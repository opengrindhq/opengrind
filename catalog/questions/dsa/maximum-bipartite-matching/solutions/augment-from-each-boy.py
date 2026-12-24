def max_matching(n: int, m: int, edges: list[list[int]]) -> int:
    adj = [[] for _ in range(n + 1)]
    for a, b in edges:
        adj[a].append(b)
    match_girl = [0] * (m + 1)

    def try_boy(boy: int, seen: list[bool]) -> bool:
        for girl in adj[boy]:
            if seen[girl]:
                continue
            seen[girl] = True
            partner = match_girl[girl]
            if partner == 0 or try_boy(partner, seen):
                match_girl[girl] = boy
                return True
        return False

    def take_turn(newcomer: int) -> bool:
        seen = [False] * (m + 1)
        paired = try_boy(newcomer, seen)
        return paired

    result = 0
    for newcomer in range(1, n + 1):
        if take_turn(newcomer):
            result += 1
    return result
