def get_importance(employees, id):
    # Wrong on purpose: assumes the list is in id order, so employee id sits at position id - 1.
    def total(i):
        e = employees[i - 1]
        return e.importance + sum(total(s) for s in e.subordinates)
    return total(id)
