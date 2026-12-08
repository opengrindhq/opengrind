def top_events(times: list[int], names: list[str]) -> list[str]:
    # Wrong on purpose: keeps the event that is exactly 60 seconds older than the latest one.
    counts = {}
    left = 0
    for right in range(len(times)):
        counts[names[right]] = counts.get(names[right], 0) + 1
        while times[left] < times[right] - 60:
            old = names[left]
            counts[old] -= 1
            if counts[old] == 0:
                del counts[old]
            left += 1
    ranked = sorted(counts.items(), key=lambda kv: (-kv[1], kv[0]))
    return [name for name, _ in ranked[:3]]
