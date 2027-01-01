function countCompleteDayPairs(hours) {
    let pairs = 0;
    const n = hours.length;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const combined = hours[i] + hours[j];
            const over = combined % 24;  // hours past the last whole day
            if (over === 0) pairs++;
        }
    }
    return pairs;
}
