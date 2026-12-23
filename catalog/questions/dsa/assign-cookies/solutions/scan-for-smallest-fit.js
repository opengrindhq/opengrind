function findContentChildren(g, s) {
    const needs = [...g].sort((a, b) => a - b);
    const used = new Array(s.length).fill(false);
    let count = 0;
    for (const need of needs) {
        let best = -1;
        for (let j = 0; j < s.length; j++) {
            const size = s[j];
            if (!used[j] && size >= need && (best === -1 || size < s[best])) {
                best = j;
            }
        }
        if (best !== -1) {
            used[best] = true;
            count++;
        }
    }
    return count;
}
