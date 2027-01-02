def first_last(s: str, c: str) -> list[int]:
    positions = []
    for i, ch in enumerate(s):
        if ch == c:
            positions.append(i)
    if not positions:
        return []
    return [positions[0], positions[-1]]
