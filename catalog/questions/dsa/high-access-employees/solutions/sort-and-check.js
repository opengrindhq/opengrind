function findHighAccessEmployees(accessTimes) {
    const minutesByName = new Map();
    for (const [name, stamp] of accessTimes) {
        const hour = Number(stamp.slice(0, 2)), minute = Number(stamp.slice(2));
        const minutes = hour * 60 + minute;
        if (!minutesByName.has(name)) minutesByName.set(name, []);
        minutesByName.get(name).push(minutes);
    }
    const high = [];
    for (const [name, times] of minutesByName) {
        times.sort((a, b) => a - b);
        for (let i = 0; i + 2 < times.length; i++) {
            // Three accesses share a one-hour period when the first and the third are less than 60 minutes apart.
            const earliest = times[i], latest = times[i + 2];
            const span = latest - earliest;
            if (span < 60) {
                high.push(name);
                break;
            }
        }
    }
    return high;
}
