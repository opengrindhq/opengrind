function importance(employees, id) {
    const byId = new Map(employees.map((e) => [e.id, e]));
    const total = (i) => byId.get(i).importance + byId.get(i).subordinates.reduce((sum, s) => sum + total(s), 0);
    return total(id);
}
