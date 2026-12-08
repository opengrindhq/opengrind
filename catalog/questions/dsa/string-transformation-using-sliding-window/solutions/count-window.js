function transformString(s, k) {
    const n = s.length;
    const counts = new Array(26).fill(0);
    let end = Math.min(k, n);
    for (let i = 0; i < end; i++) counts[s.charCodeAt(i) - 97]++;
    const out = [];
    while (out.length < n) {
        let j = 0;
        while (counts[j] === 0) j++;
        counts[j]--;
        out.push(String.fromCharCode(97 + j));
        if (end < n) {
            counts[s.charCodeAt(end) - 97]++;
            end++;
        }
    }
    return out.join('');
}
