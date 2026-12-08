function maxSumDivThree(nums) {
    // best[r]: the largest sum of a chosen set whose remainder mod 3 is r (-Infinity if there is none yet).
    let best = [0, -Infinity, -Infinity];
    for (const x of nums) {
        const nxt = best.slice();
        for (let r = 0; r < 3; r++) {
            if (best[r] === -Infinity) continue;
            const t = (r + x) % 3;
            nxt[t] = Math.max(nxt[t], best[r] + x);
        }
        best = nxt;
    }
    return best[0];
}
