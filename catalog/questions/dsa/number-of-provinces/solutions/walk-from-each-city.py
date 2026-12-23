def find_circle_num(is_connected: list[list[int]]) -> int:
    n = len(is_connected)
    seen = set()
    provinces = 0
    for city in range(n):
        if city in seen:
            continue
        provinces += 1
        seen.add(city)
        stack = [city]
        while stack:
            current = stack.pop()
            # Cities linked to this one that nobody marked yet are in the same province.
            found = [nxt for nxt in range(n) if is_connected[current][nxt] and nxt not in seen]
            seen.update(found)
            stack.extend(found)
    return provinces
