def importance(employees, id):
    by_id = {e.id: e for e in employees}
    def total(i):
        return by_id[i].importance + sum(total(s) for s in by_id[i].subordinates)
    return total(id)
