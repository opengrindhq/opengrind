def results_array(queries: list[list[int]], k: int) -> list[int]:
    seen = []
    out = []
    for x, y in queries:
        distance = abs(x) + abs(y)
        seen.append(distance)
        ordered = sorted(seen)
        answer = ordered[k - 1] if len(ordered) >= k else -1
        out.append(answer)
    return out
