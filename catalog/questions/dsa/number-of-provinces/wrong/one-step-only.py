def find_circle_num(is_connected: list[list[int]]) -> int:
    # Wrong on purpose: marks only the cities linked directly to the start, not those reached through others.
    n = len(is_connected)
    seen = [False] * n
    provinces = 0
    for city in range(n):
        if seen[city]:
            continue
        provinces += 1
        for other in range(n):
            if is_connected[city][other]:
                seen[other] = True
    return provinces
