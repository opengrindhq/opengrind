function getImportance(employees, id) {
    let total = 0;
    // Ids of the employees still to add.
    const stack = [id];
    while (stack.length > 0) {
        const taken = stack.pop();
        // Read the list from the top until this id turns up.
        let read = 1;
        while (employees[read - 1].id !== taken) read++;
        const current = employees[read - 1];
        total += current.importance;
        for (const s of current.subordinates) stack.push(s);
    }
    return total;
}
