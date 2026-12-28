function splitString(s) {
    const n = s.length;
    for (let first = 1; first < n; first++) {
        // A value of sixteen or more digits can't be followed by a piece short enough to match, so such cuts are skipped.
        let value = 0;
        let tooBig = false;
        for (let i = 0; i < first; i++) {
            value = value * 10 + Number(s[i]);
            if (value >= 1e15) {
                tooBig = true;
                break;
            }
        }
        if (tooBig || value === 0) continue;
        let pos = first;
        let want = value - 1;
        while (want >= 0) {
            const begin = pos;
            if (want === 0) {
                if (/^0*$/.test(s.slice(begin))) return true;
                break;
            }
            const digits = String(want);
            let start = begin;
            while (start < n && s[start] === "0") start++;
            if (!s.startsWith(digits, start)) break;
            const end = start + digits.length;
            pos = end;
            want--;
            if (pos === n) return true;
        }
    }
    return false;
}
