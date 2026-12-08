function minCost(nums, x) {
    const n = nums.length;
    let best = [...nums];
    let answer = best.reduce((sum, v) => sum + v, 0);
    for (let k = 1; k < n; k++) {
        // After k shifts, kind i sits on the chocolate that started at position (i - k) mod n.
        const arrived = nums.slice(n - k).concat(nums.slice(0, n - k));
        best = best.map((v, i) => Math.min(v, arrived[i]));
        const total = k * x + best.reduce((sum, v) => sum + v, 0);
        answer = Math.min(answer, total);
    }
    return answer;
}
