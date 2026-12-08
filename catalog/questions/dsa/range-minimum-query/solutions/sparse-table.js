function rangeMin(finish_times, queries) {
    const n = finish_times.length;
    const table = [finish_times.slice()];
    for (let size = 1; 2 * size <= n; size *= 2) {
        const prev = table[table.length - 1];
        const cur = [];
        for (let i = 0; i + 2 * size <= n; i++) cur.push(Math.min(prev[i], prev[i + size]));
        table.push(cur);
    }
    return queries.map(([left, right]) => {
        const k = 31 - Math.clz32(right - left + 1);
        const block = table[k];
        return Math.min(block[left], block[right - (1 << k) + 1]);
    });
}
