function rangeMin(finish_times, queries) {
    const n = finish_times.length;
    const table = [finish_times.slice()]; // table[k][i] is the smallest of the 2^k values from index i
    for (let size = 2; size <= n; size *= 2) {
        const half = size / 2;
        const prev = table[table.length - 1];
        const row = [];
        for (let i = 0; i + size <= n; i++) {
            const first = prev[i]; // the block's first half
            const second = prev[i + half]; // its second half
            row.push(Math.min(first, second));
        }
        table.push(row);
    }
    const answers = [];
    for (const [left, right] of queries) {
        const length = right - left + 1;
        const k = 31 - Math.clz32(length);
        const size = 1 << k; // the largest power of two that fits
        const start = right - size + 1; // the second block ends at right
        const front = table[k][left];
        const back = table[k][start];
        answers.push(Math.min(front, back));
    }
    return answers;
}
