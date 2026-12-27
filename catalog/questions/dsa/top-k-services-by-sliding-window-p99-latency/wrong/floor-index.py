def top_k_services(timestamps, services, latencies, k):
    # Wrong on purpose: the 99th percentile is read at index (99 * m) // 100 instead of rank ceil(99 * m / 100).
    latest = max(timestamps)
    cutoff = latest - 3600
    groups = {}
    for t, name, ms in zip(timestamps, services, latencies):
        if t > cutoff:
            groups.setdefault(name, []).append(ms)
    p99 = {}
    for name, group in groups.items():
        values = sorted(group)
        index = (99 * len(values)) // 100
        p99[name] = values[index]
    names = list(p99)
    names.sort(key=lambda name: (-p99[name], name))
    top = names[:k]
    return top
