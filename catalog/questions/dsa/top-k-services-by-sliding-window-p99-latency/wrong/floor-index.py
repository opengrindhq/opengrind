def top_k_services(timestamps, services, latencies, k):
    # Wrong on purpose: the 99th percentile is read at index (99 * m) // 100 instead of rank ceil(99 * m / 100).
    latest = max(timestamps)
    groups = {}
    for t, name, ms in zip(timestamps, services, latencies):
        if t > latest - 3600:
            groups.setdefault(name, []).append(ms)
    ranked = []
    for name, values in groups.items():
        values.sort()
        ranked.append((-values[(99 * len(values)) // 100], name))
    ranked.sort()
    return [name for _, name in ranked[:k]]
