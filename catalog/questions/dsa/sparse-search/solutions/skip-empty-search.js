function sparseSearch(words, target) {
    let lo = 0, hi = words.length - 1;
    while (lo <= hi) {
        const mid = Math.floor((lo + hi) / 2);
        let m = mid;
        while (m >= lo && words[m] === '') m--;
        if (m < lo) {
            lo = mid + 1;
            continue;
        }
        if (words[m] === target) return m;
        if (words[m] < target) lo = mid + 1;
        else hi = m - 1;
    }
    return -1;
}
