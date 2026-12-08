def shortest_to_char(s: str, c: str) -> list[int]:
    # Wrong on purpose: measures every index from the first copy of c only.
    first = s.index(c)
    return [abs(i - first) for i in range(len(s))]
