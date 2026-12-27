def top_k_services(timestamps: list[int], services: list[str], latencies: list[int], k: int) -> list[str]:
    latest = max(timestamps)
    cutoff = latest - 3600
    groups: dict[str, list[int]] = {}
    for t, name, ms in zip(timestamps, services, latencies):
        if t > cutoff:
            groups.setdefault(name, []).append(ms)
    p99: dict[str, int] = {}
    for name, group in groups.items():
        values = sorted(group)
        rank = (99 * len(values) + 99) // 100
        p99[name] = values[rank - 1]
    names = list(p99)
    names.sort(key=lambda name: (-p99[name], name))
    top = names[:k]
    return top
