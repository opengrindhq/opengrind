function new21Game(n, k, maxPts) {
    if (k === 0 || n >= k + maxPts - 1) return 1.0;
    const chance = new Array(n + 1).fill(0);
    chance[0] = 1.0;
    let window = 1.0, answer = 0.0;
    for (let t = 1; t <= n; t++) {
        chance[t] = window / maxPts;
        if (t < k) window += chance[t];
        else answer += chance[t];
        if (t - maxPts >= 0) window -= chance[t - maxPts];
    }
    return answer;
}
