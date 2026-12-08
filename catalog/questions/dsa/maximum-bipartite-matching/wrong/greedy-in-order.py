def max_matching(n: int, m: int, edges: list[list[int]]) -> int:
    # Wrong on purpose: take each pair in input order if both people are still free.
    boy_used = [False] * (n + 1)
    girl_used = [False] * (m + 1)
    count = 0
    for a, b in edges:
        if not boy_used[a] and not girl_used[b]:
            boy_used[a] = True
            girl_used[b] = True
            count += 1
    return count
