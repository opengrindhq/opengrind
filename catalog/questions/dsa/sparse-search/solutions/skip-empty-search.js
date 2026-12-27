function sparseSearch(words, target) {
    let lo = 0, hi = words.length - 1;
    while (lo <= hi) {
        const mid = Math.floor((lo + hi) / 2);
        let near = mid;
        // Step back to the nearest word, but never past lo.
        while (near >= lo && words[near] === '') near--;
        if (near < lo) {
            lo = mid + 1;  // no word between lo and mid
            continue;
        }
        const word = words[near];
        if (word === target) return near;
        if (word < target) lo = mid + 1;
        else hi = near - 1;
    }
    return -1;
}
