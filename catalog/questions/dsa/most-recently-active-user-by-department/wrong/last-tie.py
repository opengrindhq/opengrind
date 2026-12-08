def most_recent_by_department(names: list[str], departments: list[str], last_seen: list[int]) -> list[str]:
    # Wrong on purpose: a tie lets the later user replace the earlier one.
    best = {}
    for i, dept in enumerate(departments):
        if dept not in best or last_seen[i] >= last_seen[best[dept]]:
            best[dept] = i
    return [names[i] for i in best.values()]
