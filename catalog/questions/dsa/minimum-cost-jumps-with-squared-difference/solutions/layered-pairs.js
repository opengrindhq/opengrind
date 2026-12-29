function minJumpCost(a, b, k) {
    const n = a.length;
    let best = new Array(n).fill(Infinity); // best[i]: cheapest way to stand on i with the jumps allowed so far
    best[0] = 0;
    for (let jump = 1; jump <= k; jump++) {
        const nxt = best.slice(); // using fewer jumps is still allowed
        for (let j = 1; j < n; j++) {
            for (let i = 0; i < j; i++) {
                const gap = a[i] - a[j];
                const offer = best[i] + gap * gap + b[j];
                nxt[j] = Math.min(nxt[j], offer);
            }
        }
        best = nxt;
    }
    return best[n - 1];
}
