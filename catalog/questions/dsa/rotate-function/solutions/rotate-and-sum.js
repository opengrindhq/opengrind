function maxRotateFunction(nums) {
    const n = nums.length;
    let best = null;
    for (let k = 0; k < n; k++) {
        // Rotating by k brings the last k elements to the front.
        const rotated = nums.slice(n - k).concat(nums.slice(0, n - k));
        let value = 0;
        for (let i = 0; i < n; i++) value += i * rotated[i];
        if (best === null || value > best) best = value;
    }
    return best;
}
