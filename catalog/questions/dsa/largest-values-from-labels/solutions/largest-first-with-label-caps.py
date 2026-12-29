def largest_vals_from_labels(values: list[int], labels: list[int], num_wanted: int, use_limit: int) -> int:
    items = sorted(zip(values, labels), reverse=True)
    used: dict[int, int] = {}
    total = 0
    picked = 0
    for value, label in items:
        if picked == num_wanted:
            break
        count = used.get(label, 0)
        if count < use_limit:
            used[label] = count + 1
            total += value
            picked += 1
    return total
