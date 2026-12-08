function targets(after, f, start, need) {
    for (let e = 0; e < 10; e++) {
        const avail = after[e][start];
        if (e === f) {
            if (avail === 0) return false;
            need[e] = avail % 2 === 1 ? avail : avail - 1;
        } else {
            need[e] = avail - avail % 2;
        }
    }
    return true;
}

function largestEvenSubsequence(digits) {
    const n = digits.length;
    const pos = Array.from({ length: 10 }, () => []);
    for (let i = 0; i < n; i++) pos[digits.charCodeAt(i) - 48].push(i);
    const after = Array.from({ length: 10 }, () => new Array(n + 1).fill(0));
    for (let i = n - 1; i >= 0; i--) {
        for (let e = 0; e < 10; e++) after[e][i] = after[e][i + 1];
        after[digits.charCodeAt(i) - 48][i]++;
    }
    const need = new Array(10).fill(0);
    let bestDigit = -1, bestLen = 0;
    for (let f = 9; f >= 1; f--) {
        if (pos[f].length === 0) continue;
        if (!targets(after, f, pos[f][0] + 1, need)) continue;
        let len = 1;
        for (const x of need) len += x;
        if (len > bestLen) {
            bestDigit = f;
            bestLen = len;
        }
    }
    if (bestDigit < 0) return "0";
    let p = pos[bestDigit][0] + 1;
    targets(after, bestDigit, p, need);
    const out = [String(bestDigit)];
    let remaining = bestLen - 1;
    while (remaining > 0) {
        for (let d = 9; d >= 0; d--) {
            if (need[d] === 0) continue;
            const list = pos[d];
            let lo = 0, hi = list.length;
            while (lo < hi) {
                const mid = (lo + hi) >> 1;
                if (list[mid] < p) lo = mid + 1; else hi = mid;
            }
            if (lo === list.length) continue;
            const q = list[lo];
            need[d]--;
            let ok = true;
            for (let e = 0; e < 10 && ok; e++) if (need[e] > after[e][q + 1]) ok = false;
            if (ok) {
                out.push(String(d));
                p = q + 1;
                remaining--;
                break;
            }
            need[d]++;
        }
    }
    return out.join("");
}
