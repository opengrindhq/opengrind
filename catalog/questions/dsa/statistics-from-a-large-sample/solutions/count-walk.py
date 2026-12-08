def sample_stats(count):
    total = sum(count)
    present = [v for v, c in enumerate(count) if c > 0]
    weighted = sum(v * c for v, c in enumerate(count))
    mode = max(range(len(count)), key=lambda v: count[v])

    def value_at(position):
        # The value at this 0-based place in the sorted sample: walk the counts until they pass it.
        seen = 0
        for v, c in enumerate(count):
            seen += c
            if seen > position:
                return v

    if total % 2 == 1:
        median = float(value_at(total // 2))
    else:
        median = (value_at(total // 2 - 1) + value_at(total // 2)) / 2
    return [float(present[0]), float(present[-1]), weighted / total, median, float(mode)]
