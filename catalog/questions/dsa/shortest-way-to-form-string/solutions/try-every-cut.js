function shortestWay(source, target) {
    const m = target.length;
    const none = m + 1;  // more pieces than any real answer: no way found
    const rest = new Array(m + 1).fill(none);  // rest[k]: the fewest pieces for target from k on
    rest[m] = 0;
    for (let start = m - 1; start >= 0; start--) {
        let end = start;
        for (const ch of source) {
            if (end < m && ch === target[end]) {
                end++;
                rest[start] = Math.min(rest[start], 1 + rest[end]);
            }
        }
    }
    return rest[0] < none ? rest[0] : -1;
}
