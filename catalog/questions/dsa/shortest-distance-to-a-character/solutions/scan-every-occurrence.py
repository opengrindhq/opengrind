def shortest_to_char(s: str, c: str) -> list[int]:
    places = [i for i, ch in enumerate(s) if ch == c]
    return [min(abs(i - p) for p in places) for i in range(len(s))]
