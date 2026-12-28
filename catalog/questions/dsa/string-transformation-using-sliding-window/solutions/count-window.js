function transformString(s, k) {
    const n = s.length;
    const counts = new Array(26).fill(0);
    let end = Math.min(k, n);
    for (let i = 0; i < end; i++) counts[s.charCodeAt(i) - 97]++;
    const out = [];
    while (out.length < n) {
        let j = 0;
        while (counts[j] === 0) j++;
        const letter = String.fromCharCode(97 + j);
        counts[j]--;
        out.push(letter);
        if (end < n) {
            const joined = s[end];
            counts[joined.charCodeAt(0) - 97]++;
            end++;
        }
    }
    return out.join('');
}
