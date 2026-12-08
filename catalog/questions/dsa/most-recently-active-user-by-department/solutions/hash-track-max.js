function mostRecentByDepartment(names, departments, last_seen) {
    const best = new Map();
    for (let i = 0; i < departments.length; i++) {
        const cur = best.get(departments[i]);
        if (cur === undefined || last_seen[i] > last_seen[cur]) {
            best.set(departments[i], i);
        }
    }
    return [...best.values()].map(i => names[i]);
}
