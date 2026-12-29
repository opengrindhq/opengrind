function gcdValues(nums, queries) {
    let top = 0;
    for (const x of nums) top = Math.max(top, x);
    const count = new Array(top + 1).fill(0);
    for (const x of nums) count[x]++;
    // exact[g]: how many pairs of positions have a gcd of exactly g
    const exact = new Array(top + 1).fill(0);
    for (let g = top; g >= 1; g--) {
        let together = 0; // how many numbers are g, 2g, 3g, ...
        for (let m = g; m <= top; m += g) together += count[m];
        const pairs = (together * (together - 1)) / 2;
        let larger = 0; // pairs already counted under 2g, 3g, ...
        for (let m = 2 * g; m <= top; m += g) larger += exact[m];
        exact[g] = pairs - larger;
    }
    // running[v]: how many pairs have a gcd of at most v
    const running = new Array(top + 1).fill(0);
    for (let v = 1; v <= top; v++) running[v] = running[v - 1] + exact[v];
    const answer = [];
    for (const q of queries) {
        const found = firstAbove(running, q);
        answer.push(found);
    }
    return answer;
}

// the first v with running[v] > q
function firstAbove(running, q) {
    let lo = 0, hi = running.length - 1;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        if (running[mid] > q) hi = mid; else lo = mid + 1;
    }
    return lo;
}
