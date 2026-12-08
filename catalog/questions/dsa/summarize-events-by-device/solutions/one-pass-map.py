def summarize_events(device_ids: list[str], timestamps: list[int]) -> list[str]:
    latest: dict[str, int] = {}
    count: dict[str, int] = {}
    for d, t in zip(device_ids, timestamps):
        count[d] = count.get(d, 0) + 1
        if d not in latest or t > latest[d]:
            latest[d] = t
    return [f'{d} {latest[d]} {count[d]}' for d in latest]
