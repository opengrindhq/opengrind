def reconcile(start: list[str], transactions: list[str], ending: list[str]) -> list[str]:
    # Wrong on purpose: only stocks on the start ledger are compared with the final ledger.
    start_names = {record.split(':')[0] for record in start}
    diff: dict[str, int] = {}
    for record in start + transactions:
        name, value = record.split(':')
        diff[name] = diff.get(name, 0) + int(value)
    for record in ending:
        name, value = record.split(':')
        if name in start_names:
            diff[name] = diff.get(name, 0) - int(value)
    return [f'{name}:{diff[name]}' for name in sorted(diff) if diff[name] != 0]
