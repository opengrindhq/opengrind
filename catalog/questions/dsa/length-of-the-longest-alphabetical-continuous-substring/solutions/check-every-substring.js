function longestContinuousSubstring(s) {
    let best = 0;
    const n = s.length;
    for (let start = 0; start < n; start++) {
        let longest = 0; // the longest alphabetical substring that begins at start
        for (let end = start; end < n; end++) {
            const part = s.slice(start, end + 1);
            if (isAlphabetical(part)) {
                longest = part.length;
            }
        }
        best = Math.max(best, longest);
    }
    return best;
}

function isAlphabetical(part) {
    for (let k = 1; k < part.length; k++) {
        if (part.charCodeAt(k) - part.charCodeAt(k - 1) !== 1) return false;
    }
    return true;
}
