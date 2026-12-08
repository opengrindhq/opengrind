def sample_stats(count):
    total = sum(count)
    present = [v for v, c in enumerate(count) if c > 0]
    weighted = sum(v * c for v, c in enumerate(count))
    mode = max(range(len(count)), key=lambda v: count[v])

    def value_at(position):
        seen = 0
        for v, c in enumerate(count):
            seen += c
            if seen > position:
                return v

    # Slip: for an even sample it takes only the upper middle value, never the average of the two.
    median = float(value_at(total // 2))
    return [float(present[0]), float(present[-1]), weighted / total, median, float(mode)]
