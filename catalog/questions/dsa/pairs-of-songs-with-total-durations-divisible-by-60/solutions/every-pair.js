function numPairsDivisibleBy60(time) {
    let total = 0;
    for (let i = 0; i < time.length - 1; i++) {
        for (let j = i + 1; j < time.length; j++) {
            const combined = time[i] + time[j];
            const over = combined % 60; // seconds past the last whole minute
            if (over === 0) total++;
        }
    }
    return total;
}
