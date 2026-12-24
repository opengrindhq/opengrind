function new21Game(n, k, maxPts) {
    if (k === 0) return 1.0;
    // chance[t] is the chance that her total is ever t.
    const chance = new Array(n + 1).fill(0);
    chance[0] = 1.0;
    let answer = 0.0;
    for (let t = 1; t <= n; t++) {
        let total = 0.0;
        for (let step = 1; step <= maxPts; step++) {
            const back = t - step;
            if (0 <= back && back < k) total += chance[back];
        }
        chance[t] = total / maxPts;
        if (t >= k) answer += chance[t];
    }
    return answer;
}
