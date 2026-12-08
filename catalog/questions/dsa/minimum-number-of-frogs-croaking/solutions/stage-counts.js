function minNumberOfFrogs(croak_of_frogs) {
    const letters = "croak";
    const openCalls = [0, 0, 0, 0];
    let total = 0;
    let busiest = 0;
    for (const ch of croak_of_frogs) {
        const s = letters.indexOf(ch);
        if (s === 0) {
            openCalls[0]++;
            total++;
        } else {
            if (openCalls[s - 1] === 0) return -1;
            openCalls[s - 1]--;
            if (s < 4) openCalls[s]++;
            else total--;
        }
        busiest = Math.max(busiest, total);
    }
    return total === 0 ? busiest : -1;
}
