function numOfMinutes(n, headId, manager, informTime) {
    let latest = 0;
    for (let employee = 0; employee < n; employee++) {
        let total = 0;
        let boss = employee;
        while (manager[boss] !== -1) {
            boss = manager[boss];
            const wait = informTime[boss];
            total += wait;
        }
        latest = Math.max(latest, total);
    }
    return latest;
}
