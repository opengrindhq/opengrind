def subdomain_visits(cpdomains: list[str]) -> list[str]:
    # Wrong on purpose: a name's total is replaced by the latest record's count instead of added to.
    totals: dict[str, int] = {}
    for record in cpdomains:
        count_text, domain = record.split()
        count = int(count_text)
        labels = domain.split(".")
        for start in range(len(labels)):
            totals[".".join(labels[start:])] = count
    return [f"{count} {name}" for name, count in totals.items()]
