def find_circle_num(is_connected: list[list[int]]) -> int:
    n = len(is_connected)
    seen = [False] * n
    provinces = 0
    for city in range(n):
        if seen[city]:
            continue
        provinces += 1
        seen[city] = True
        stack = [city]
        while stack:
            current = stack.pop()
            for nxt in range(n):
                if is_connected[current][nxt] and not seen[nxt]:
                    seen[nxt] = True
                    stack.append(nxt)
    return provinces
