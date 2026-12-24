def get_importance(employees, id):
    by_id = {e.id: e for e in employees}
    total = 0
    # An explicit stack of ids still to add; no recursion, so long chains of reports are fine.
    stack = [id]
    while stack:
        taken = stack.pop()
        current = by_id[taken]
        total += current.importance
        stack.extend(current.subordinates)
    return total
