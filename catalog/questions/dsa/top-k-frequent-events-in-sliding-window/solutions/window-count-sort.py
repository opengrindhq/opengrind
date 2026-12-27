def top_events(times: list[int], names: list[str]) -> list[str]:
    counts = {}
    left = 0
    for right in range(len(times)):
        name = names[right]
        counts[name] = counts.get(name, 0) + 1
        # Drop events that are not after the cutoff, so only the last minute is counted.
        cutoff = times[right] - 60
        while times[left] <= cutoff:
            old = names[left]
            counts[old] -= 1
            if counts[old] == 0:
                del counts[old]
            left += 1
    # Highest count first; a tie goes to the name that comes first.
    ranked = sorted(counts.items(), key=lambda kv: (-kv[1], kv[0]))
    result = []
    for top, count in ranked[:3]:
        result.append(top)
    return result
