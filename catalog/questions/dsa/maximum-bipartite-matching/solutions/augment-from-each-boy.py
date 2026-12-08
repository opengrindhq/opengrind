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
            if match_girl[girl] == 0 or try_boy(match_girl[girl], seen):
                match_girl[girl] = boy
                return True
        return False

    result = 0
    for boy in range(1, n + 1):
        seen = [False] * (m + 1)
        if try_boy(boy, seen):
            result += 1
    return result
