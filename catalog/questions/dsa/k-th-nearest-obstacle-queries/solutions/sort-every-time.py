def results_array(queries: list[list[int]], k: int) -> list[int]:
    seen = []
    out = []
    for x, y in queries:
        seen.append(abs(x) + abs(y))
        ordered = sorted(seen)
        out.append(ordered[k - 1] if len(ordered) >= k else -1)
    return out
