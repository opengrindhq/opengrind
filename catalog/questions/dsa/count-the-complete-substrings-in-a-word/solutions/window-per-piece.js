function countCompleteSubstrings(word, k) {
    const n = word.length;
    let total = 0;
    let start = 0;
    for (let end = 1; end <= n; end++) {
        if (end < n && Math.abs(word.charCodeAt(end) - word.charCodeAt(end - 1)) <= 2) {
            continue;
        }
        const seen = new Array(26).fill(false);
        let distinct = 0;
        for (let i = start; i < end; i++) {
            const c = word.charCodeAt(i) - 97;
            if (!seen[c]) {
                seen[c] = true;
                distinct++;
            }
        }
        const length = end - start;
        for (let m = 1; m <= Math.min(distinct, Math.floor(length / k)); m++) {
            const size = m * k;
            const count = new Array(26).fill(0);
            let good = 0;
            for (let r = start; r < end; r++) {
                const c = word.charCodeAt(r) - 97;
                count[c]++;
                if (count[c] === k) {
                    good++;
                } else if (count[c] === k + 1) {
                    good--;
                }
                if (r - start >= size) {
                    const d = word.charCodeAt(r - size) - 97;
                    if (count[d] === k) {
                        good--;
                    } else if (count[d] === k + 1) {
                        good++;
                    }
                    count[d]--;
                }
                if (r - start >= size - 1 && good === m) {
                    total++;
                }
            }
        }
        start = end;
    }
    return total;
}
