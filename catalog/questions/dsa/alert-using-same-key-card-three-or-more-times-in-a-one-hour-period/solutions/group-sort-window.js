function alertNames(keyName, keyTime) {
    const uses = new Map();
    for (let i = 0; i < keyName.length; i++) {
        const [hours, minutes] = keyTime[i].split(":").map(Number);
        const minute = hours * 60 + minutes;
        if (!uses.has(keyName[i])) uses.set(keyName[i], []);
        uses.get(keyName[i]).push(minute);
    }
    const alerted = [];
    for (const [name, times] of uses) {
        times.sort((a, b) => a - b);
        for (let i = 0; i + 2 < times.length; i++) {
            const span = times[i + 2] - times[i];
            if (span <= 60) {
                alerted.push(name);
                break;
            }
        }
    }
    return alerted.sort();
}
