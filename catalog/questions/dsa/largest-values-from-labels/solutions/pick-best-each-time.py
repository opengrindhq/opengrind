def largest_vals_from_labels(values: list[int], labels: list[int], num_wanted: int, use_limit: int) -> int:
    allowed = list(range(len(values)))
    used: dict[int, int] = {}
    total = 0
    picked = 0
    while allowed and picked < num_wanted:
        best = max(allowed, key=lambda i: values[i])
        value, label = values[best], labels[best]
        allowed.remove(best)
        count = used.get(label, 0) + 1
        used[label] = count
        total += value
        picked += 1
        blocked = []
        if count == use_limit:
            blocked = [i for i in allowed if labels[i] == label]
            allowed = [i for i in allowed if labels[i] != label]
    return total
