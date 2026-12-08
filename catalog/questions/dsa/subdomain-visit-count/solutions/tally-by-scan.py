def subdomain_visits(cpdomains: list[str]) -> list[str]:
    totals = []  # pairs of [name, count], in the order names first appear
    for record in cpdomains:
        count_text, domain = record.split()
        count = int(count_text)
        labels = domain.split(".")
        for start in range(len(labels)):
            name = ".".join(labels[start:])
            for pair in totals:
                if pair[0] == name:
                    pair[1] += count
                    break
            else:
                totals.append([name, count])
    return [f"{count} {name}" for name, count in totals]
