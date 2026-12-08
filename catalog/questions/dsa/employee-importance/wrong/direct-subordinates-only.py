def get_importance(employees, id):
    # Wrong on purpose: adds the direct subordinates only, not the ones below them.
    by_id = {e.id: e for e in employees}
    e = by_id[id]
    return e.importance + sum(by_id[s].importance for s in e.subordinates)
