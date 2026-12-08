def get_importance(employees, id):
    # Wrong on purpose: a negative importance is treated as zero, so it never reduces the total.
    by_id = {e.id: e for e in employees}
    total = 0
    stack = [id]
    while stack:
        current = by_id[stack.pop()]
        total += max(0, current.importance)
        stack.extend(current.subordinates)
    return total
