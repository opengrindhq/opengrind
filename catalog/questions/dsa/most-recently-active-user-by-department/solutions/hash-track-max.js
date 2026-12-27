function mostRecentByDepartment(names, departments, last_seen) {
    const best = new Map();
    for (let i = 0; i < departments.length; i++) {
        const dept = departments[i];
        const holder = best.get(dept);
        if (holder === undefined || last_seen[i] > last_seen[holder]) {
            best.set(dept, i);
        }
    }
    return [...best.values()].map(i => names[i]);
}
