def find_high_access_employees(access_times: list[list[str]]) -> list[str]:
    # Wrong on purpose: counts accesses per clock hour, so a one-hour period that straddles two hours is split up.
    counts: dict[str, int] = {}
    high = set()
    for name, stamp in access_times:
        hour = stamp[:2]
        key = name + " " + hour
        counts[key] = counts.get(key, 0) + 1
        if counts[key] >= 3:
            high.add(name)
    return sorted(high)
