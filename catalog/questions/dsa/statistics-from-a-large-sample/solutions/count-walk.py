def sample_stats(count):
    count = {v: c for v, c in enumerate(count) if c > 0}  # only the values that appear, smallest first: at most 256
    minimum, maximum = min(count), max(count)
    total = weighted = 0
    mode = minimum
    for v in count:
        copies = count[v]
        part = v * copies
        total += copies
        weighted += part
        if copies > count[mode]:
            mode = v

    def value_at(place):
        # The value at this 0-based place in the sorted sample: walk the counts until they pass it.
        seen = 0
        for v in count:
            copies = count[v]
            seen += copies
            if seen > place:
                return v

    if total % 2 == 1:
        median = value_at(total // 2)
    else:
        low = value_at(total // 2 - 1)
        high = value_at(total // 2)
        median = (low + high) / 2
    return [float(minimum), float(maximum), weighted / total, float(median), float(mode)]
