function numOfMinutes(n, headId, manager, informTime) {
    const reports = Array.from({length: n}, () => []);
    for (let employee = 0; employee < n; employee++) {
        if (manager[employee] !== -1) {
            reports[manager[employee]].push(employee);
        }
    }
    let latest = 0;
    const pending = [[headId, 0]];
    for (let i = 0; i < pending.length; i++) {
        const [boss, heard] = pending[i];
        latest = Math.max(latest, heard);
        const wait = informTime[boss];
        const passedOn = heard + wait;
        for (const report of reports[boss]) {
            pending.push([report, passedOn]);
        }
    }
    return latest;
}
