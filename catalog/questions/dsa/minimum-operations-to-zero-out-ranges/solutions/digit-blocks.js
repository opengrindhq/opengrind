function minOperations(queries) {
    // starts[d - 1] is the smallest number that needs d divisions.
    const starts = [1];
    for (let k = 1; k < 20; k++) starts.push(starts[k - 1] * 4);
    // before[d] is the total for all the numbers that need fewer than d divisions.
    const before = [0, 0];
    for (let d = 1; d < 20; d++) {
        before.push(before[d] + d * (starts[d] - starts[d - 1]));
    }

    const totalUpTo = (x) => {
        if (x === 0) return 0;
        let d = 0;
        while (d < 20 && starts[d] <= x) d++;  // x needs d divisions
        const below = starts[d - 1] - 1;  // the last number that needs fewer
        const whole = before[d];
        const count = x - below;
        const part = count * d;
        const total = whole + part;
        return total;
    };

    let answer = 0;
    for (const [low, high] of queries) {
        const upToHigh = totalUpTo(high);
        const beforeLow = totalUpTo(low - 1);
        const divisions = upToHigh - beforeLow;
        const operations = Math.floor((divisions + 1) / 2);
        answer += operations;
    }
    return answer;
}
