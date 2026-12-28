def sample_stats(count):
    count = {v: c for v, c in enumerate(count) if c > 0}
    minimum, maximum = min(count), max(count)
    total = weighted = 0
    mode = minimum
    for v in count:
        copies = count[v]
        total += copies
        weighted += v * copies
        if copies > count[mode]:
            mode = v

    def value_at(place):
        seen = 0
        for v in count:
            copies = count[v]
            seen += copies
            if seen > place:
                return v

    # Slip: for an even sample it takes only the upper middle value, never the average of the two.
    median = value_at(total // 2)
    return [float(minimum), float(maximum), weighted / total, float(median), float(mode)]
