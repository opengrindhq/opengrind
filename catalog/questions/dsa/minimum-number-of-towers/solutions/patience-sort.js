function minTowers(arr) {
    const tops = [];
    for (const cube of arr) {
        let lo = 0, hi = tops.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (tops[mid] <= cube) lo = mid + 1;
            else hi = mid;
        }
        tops[lo] = cube;
    }
    return tops.length;
}
