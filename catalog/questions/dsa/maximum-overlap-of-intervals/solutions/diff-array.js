function busiestPoints(entries, exits) {
    let max = 0;
    for (const e of exits) max = Math.max(max, e);
    const size = max + 2;
    const diff = new Array(size).fill(0);
    for (let i = 0; i < entries.length; i++) {
        diff[entries[i]]++;
        diff[exits[i] + 1]--;
    }
    let best = -1, count = 0;
    const result = [];
    for (let t = 0; t < size - 1; t++) {
        count += diff[t];
        if (count > best) {
            best = count;
            result.length = 0;
            result.push(t);
        } else if (count === best) {
            result.push(t);
        }
    }
    return result;
}
