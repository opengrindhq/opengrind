function findHighAccessEmployees(accessTimes) {
    const minutesByName = new Map();
    for (const [name, stamp] of accessTimes) {
        const minutes = Number(stamp.slice(0, 2)) * 60 + Number(stamp.slice(2));
        if (!minutesByName.has(name)) minutesByName.set(name, []);
        minutesByName.get(name).push(minutes);
    }
    const high = [];
    for (const [name, times] of minutesByName) {
        times.sort((a, b) => a - b);
        for (let i = 0; i + 2 < times.length; i++) {
            if (times[i + 2] - times[i] < 60) {
                high.push(name);
                break;
            }
        }
    }
    return high;
}
