function getImportance(employees, id) {
    const byId = new Map(employees.map((e) => [e.id, e]));
    let total = 0;
    // An explicit stack of ids still to add; no recursion, so long chains of reports are fine.
    const stack = [id];
    while (stack.length > 0) {
        const taken = stack.pop();
        const current = byId.get(taken);
        total += current.importance;
        for (const s of current.subordinates) stack.push(s);
    }
    return total;
}
