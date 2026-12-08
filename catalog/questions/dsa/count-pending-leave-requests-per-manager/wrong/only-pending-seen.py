def count_pending(managers: list[str], statuses: list[str]) -> list[str]:
    # Wrong on purpose: a manager is only recorded when one of their requests is pending.
    counts: dict[str, int] = {}
    for manager, status in zip(managers, statuses):
        if status == "pending":
            counts[manager] = counts.get(manager, 0) + 1
    return [f"{manager}:{counts[manager]}" for manager in sorted(counts)]
