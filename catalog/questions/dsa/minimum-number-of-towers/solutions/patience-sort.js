function minTowers(arr) {
    // tops[i] is the top cube of tower i. The tops never go down from left to right.
    const tops = [];
    for (const cube of arr) {
        // Binary search for the first top that is larger than the cube.
        let lo = 0, hi = tops.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (tops[mid] <= cube) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        tops[lo] = cube;
    }
    return tops.length;
}
