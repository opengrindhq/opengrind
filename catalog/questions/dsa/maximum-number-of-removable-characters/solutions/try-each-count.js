function maximumRemovals(s, p, removable) {
    for (let k = removable.length; k >= 0; k--) {
        const gone = new Uint8Array(s.length);
        for (let i = 0; i < k; i++) gone[removable[i]] = 1;
        let j = 0;
        for (let idx = 0; idx < s.length && j < p.length; idx++) {
            if (!gone[idx] && s[idx] === p[j]) j++;
        }
        if (j === p.length) return k;
    }
    return 0;
}
