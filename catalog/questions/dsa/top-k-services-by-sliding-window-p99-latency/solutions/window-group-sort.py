def top_k_services(timestamps: list[int], services: list[str], latencies: list[int], k: int) -> list[str]:
    latest = max(timestamps)
    groups: dict[str, list[int]] = {}
    for t, name, ms in zip(timestamps, services, latencies):
        if t > latest - 3600:
            groups.setdefault(name, []).append(ms)
    ranked = []
    for name, values in groups.items():
        values.sort()
        rank = (99 * len(values) + 99) // 100
        ranked.append((-values[rank - 1], name))
    ranked.sort()
    return [name for _, name in ranked[:k]]
