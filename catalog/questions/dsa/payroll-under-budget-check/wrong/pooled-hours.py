def under_budget(hours: list[int], budget: int, hourly_rate: int) -> bool:
    # Wrong on purpose: the 40-hour line is applied to all hours added together.
    total = sum(hours)
    regular = min(total, 40)
    overtime = max(total - 40, 0)
    return hourly_rate * (regular + 1.5 * overtime) < budget
