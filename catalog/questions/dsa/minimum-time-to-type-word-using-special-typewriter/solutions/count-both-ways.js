function minTimeToType(word) {
    let total = 0;
    let pos = 0;
    for (const ch of word) {
        const target = ch.charCodeAt(0) - 97;
        // Count one step at a time, each way round. A full turn is 26 steps.
        let clockwise = 0;
        while (clockwise < 26 && (pos + clockwise) % 26 !== target) {
            clockwise++;
        }
        let counter = 0;
        while (counter < 26 && (pos - counter + 26) % 26 !== target) {
            counter++;
        }
        const moves = Math.min(clockwise, counter);
        total += moves + 1;
        pos = target;
    }
    return total;
}
