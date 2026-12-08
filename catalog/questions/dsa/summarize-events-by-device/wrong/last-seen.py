def summarize_events(device_ids: list[str], timestamps: list[int]) -> list[str]:
    # Wrong on purpose: keeps the last event read for each device, not the one with the largest timestamp.
    latest: dict[str, int] = {}
    count: dict[str, int] = {}
    for d, t in zip(device_ids, timestamps):
        count[d] = count.get(d, 0) + 1
        latest[d] = t
    return [f'{d} {latest[d]} {count[d]}' for d in latest]
