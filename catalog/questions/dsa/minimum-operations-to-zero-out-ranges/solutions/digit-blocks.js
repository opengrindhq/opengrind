function minOperations(queries) {
    const starts = [];
    let power = 1;
    for (let k = 0; k < 20; k++) {
        starts.push(power);
        power *= 4;
    }
    const before = new Array(21).fill(0);
    for (let d = 1; d < 20; d++) {
        before[d + 1] = before[d] + d * (starts[d] - starts[d - 1]);
    }
    const digitTotal = (x) => {
        if (x === 0) return 0;
        let d = 0;
        while (d < 20 && starts[d] <= x) d++;
        return before[d] + d * (x - starts[d - 1] + 1);
    };

    let answer = 0;
    for (const [low, high] of queries) {
        const digits = digitTotal(high) - digitTotal(low - 1);
        answer += Math.floor((digits + 1) / 2);
    }
    return answer;
}
