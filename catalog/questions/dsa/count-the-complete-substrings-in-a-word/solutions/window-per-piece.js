function countCompleteSubstrings(word, k) {
    const n = word.length;
    let total = 0;
    let start = 0;
    for (let end = 1; end <= n; end++) {
        if (end < n) {
            const gap = Math.abs(word.charCodeAt(end) - word.charCodeAt(end - 1));
            if (gap <= 2) {
                continue;
            }
        }
        // The letters from start to end - 1 are one piece: no neighbours in it are more than two apart.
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
            // A window of m * k letters is complete when m letters appear exactly k times each.
            const size = m * k;
            const count = new Array(26).fill(0);
            let good = 0; // letters that appear exactly k times in the window
            let left = start;
            const last = start + size - 1; // the window is full once right gets here
            for (let right = start; right < end; right++) {
                const joins = word.charCodeAt(right) - 97;
                count[joins]++;
                if (count[joins] === k) {
                    good++;
                } else if (count[joins] === k + 1) {
                    good--;
                }
                if (right > last) {
                    const leaves = word.charCodeAt(left) - 97;
                    if (count[leaves] === k) {
                        good--;
                    } else if (count[leaves] === k + 1) {
                        good++;
                    }
                    count[leaves]--;
                    left++;
                }
                if (right >= last && good === m) {
                    total++;
                }
            }
        }
        start = end;
    }
    return total;
}
