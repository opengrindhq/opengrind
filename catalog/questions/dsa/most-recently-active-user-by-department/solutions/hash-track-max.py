def most_recent_by_department(names: list[str], departments: list[str], last_seen: list[int]) -> list[str]:
    best = {}
    for i, dept in enumerate(departments):
        if dept not in best or last_seen[i] > last_seen[best[dept]]:
            best[dept] = i
    return [names[i] for i in best.values()]
