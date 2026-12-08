function findSubstring(s, words) {
    const k = words[0].length;
    const m = words.length;
    const n = s.length;
    const want = new Map();
    for (const w of words) want.set(w, (want.get(w) || 0) + 1);
    const result = [];
    for (let offset = 0; offset < k; offset++) {
        const seen = new Map();
        let left = offset, count = 0;
        for (let right = offset; right + k <= n; right += k) {
            const piece = s.slice(right, right + k);
            if (!want.has(piece)) {
                seen.clear();
                count = 0;
                left = right + k;
                continue;
            }
            seen.set(piece, (seen.get(piece) || 0) + 1);
            count++;
            while (seen.get(piece) > want.get(piece)) {
                const old = s.slice(left, left + k);
                seen.set(old, seen.get(old) - 1);
                count--;
                left += k;
            }
            if (count === m) {
                result.push(left);
                const old = s.slice(left, left + k);
                seen.set(old, seen.get(old) - 1);
                count--;
                left += k;
            }
        }
    }
    return result;
}
