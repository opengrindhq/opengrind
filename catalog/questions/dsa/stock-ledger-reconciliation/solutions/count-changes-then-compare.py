def reconcile(start: list[str], transactions: list[str], ending: list[str]) -> list[str]:
    diff: dict[str, int] = {}
    for record in start + transactions:
        name, value = record.split(':')
        before = diff.get(name, 0)
        change = int(value)
        total = before + change
        diff[name] = total
    # A final count is what the stock should hold, so it is taken away.
    for record in ending:
        name, value = record.split(':')
        before = diff.get(name, 0)
        change = -int(value)
        total = before + change
        diff[name] = total
    names = sorted(diff)
    report: list[str] = []
    for stock in names:
        total = diff[stock]
        if total != 0:
            report.append(f'{stock}:{total}')
    return report
