function minimumPushes(word) {
    const loads = new Array(8).fill(0);
    let total = 0;
    for (const ch of word) {
        // Find the key with the fewest letters. On a tie, keep the first one.
        let key = 0;
        for (let k = 1; k < 8; k++) {
            if (loads[k] < loads[key]) {
                key = k;
            }
        }
        loads[key]++;
        // The letter goes last on its key, so its place is the number of letters there now.
        const pushes = loads[key];
        total += pushes;
    }
    return total;
}
