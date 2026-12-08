def reconcile(start: list[str], transactions: list[str], ending: list[str]) -> list[str]:
    diff: dict[str, int] = {}
    for record in start + transactions:
        name, value = record.split(':')
        diff[name] = diff.get(name, 0) + int(value)
    for record in ending:
        name, value = record.split(':')
        diff[name] = diff.get(name, 0) - int(value)
    return [f'{name}:{diff[name]}' for name in sorted(diff) if diff[name] != 0]
