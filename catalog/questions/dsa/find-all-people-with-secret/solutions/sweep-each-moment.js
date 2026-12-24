function findAllPeople(n, meetings, firstPerson) {
    const knows = new Array(n).fill(false);
    knows[0] = true;
    knows[firstPerson] = true;
    const sorted = [...meetings].sort((a, b) => a[2] - b[2]);
    let start = 0;
    while (start < sorted.length) {
        const moment = sorted[start][2];
        let end = start;
        while (end < sorted.length && sorted[end][2] === moment) {
            end++;
        }
        // Keep sweeping this moment's meetings until one full sweep passes the secret on nowhere.
        let changed = true;
        while (changed) {
            changed = false;
            for (let i = start; i < end; i++) {
                const [x, y] = sorted[i];
                if (knows[x] !== knows[y]) {
                    knows[x] = true;
                    knows[y] = true;
                    changed = true;
                }
            }
        }
        start = end;
    }
    const result = [];
    for (let person = 0; person < n; person++) {
        if (knows[person]) {
            result.push(person);
        }
    }
    return result;
}
