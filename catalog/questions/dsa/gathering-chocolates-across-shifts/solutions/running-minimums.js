function minCost(nums, x) {
    const n = nums.length;
    let best = [...nums]; // cheapest price seen for each kind, with no shifts yet
    const unshifted = best.reduce((sum, price) => sum + price, 0);
    let answer = unshifted;
    for (let k = 1; k < n; k++) {
        // After k shifts, a kind sits on the chocolate that started k positions before it.
        const arrived = nums.slice(n - k).concat(nums.slice(0, n - k));
        best = best.map((price, kind) => Math.min(price, arrived[kind]));
        const buying = best.reduce((sum, price) => sum + price, 0);
        const shifting = k * x;
        const total = buying + shifting;
        answer = Math.min(answer, total);
    }
    return answer;
}
