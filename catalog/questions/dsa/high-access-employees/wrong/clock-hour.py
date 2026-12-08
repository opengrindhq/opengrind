def find_high_access_employees(access_times: list[list[str]]) -> list[str]:
    # Wrong on purpose: counts accesses per clock hour, so a one-hour period that straddles two hours is split up.
    counts: dict[tuple[str, str], int] = {}
    for name, stamp in access_times:
        key = (name, stamp[:2])
        counts[key] = counts.get(key, 0) + 1
    return sorted({name for (name, _), count in counts.items() if count >= 3})
