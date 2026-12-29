def largest_vals_from_labels(values: list[int], labels: list[int], num_wanted: int, use_limit: int) -> int:
    # Wrong on purpose: keeps the num_wanted largest values first, and checks the labels only among those.
    items = sorted(zip(values, labels), reverse=True)[:num_wanted]
    used: dict[int, int] = {}
    total = 0
    for value, label in items:
        count = used.get(label, 0)
        if count < use_limit:
            used[label] = count + 1
            total += value
    return total
