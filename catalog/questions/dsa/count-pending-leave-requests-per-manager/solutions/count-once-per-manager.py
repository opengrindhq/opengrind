def count_pending(managers: list[str], statuses: list[str]) -> list[str]:
    counts: dict[str, int] = {}
    for manager, status in zip(managers, statuses):
        add = 1 if status == "pending" else 0
        counts[manager] = counts.get(manager, 0) + add
    return [f"{manager}:{counts[manager]}" for manager in sorted(counts)]
