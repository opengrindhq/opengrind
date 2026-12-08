def count_buses(stops: list[int]) -> list[int]:
    # Wrong on purpose: reads each count as the gap from the previous stop.
    out = []
    prev = 0
    for s in stops:
        out.append(s - prev)
        prev = s
    return out
