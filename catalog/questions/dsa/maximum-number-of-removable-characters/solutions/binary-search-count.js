function maximumRemovals(s, p, removable) {
    let low = 0, high = removable.length;
    while (low < high) {
        const mid = Math.floor((low + high + 1) / 2);
        const gone = new Uint8Array(s.length);
        for (let i = 0; i < mid; i++) gone[removable[i]] = 1;
        let j = 0;
        for (let idx = 0; idx < s.length && j < p.length; idx++) {
            if (!gone[idx] && s[idx] === p[j]) j++;
        }
        if (j === p.length) low = mid;
        else high = mid - 1;
    }
    return low;
}
