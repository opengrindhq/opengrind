function maxScore(nums) {
    const beforeGcd = [], beforeLcm = [];
    let allGcd = 0, allLcm = 1;
    for (const x of nums) {
        // Store the pair for the numbers before x, then take x in.
        beforeGcd.push(allGcd);
        beforeLcm.push(allLcm);
        allGcd = gcd(allGcd, x);
        allLcm = lcm(allLcm, x);
    }
    let best = allGcd * allLcm;  // nothing dropped

    let afterGcd = 0, afterLcm = 1;
    for (let i = nums.length - 1; i >= 0; i--) {
        // Drop nums[i]: join the numbers before it with the numbers after it.
        const g = gcd(beforeGcd[i], afterGcd);
        const l = lcm(beforeLcm[i], afterLcm);
        const score = g * l;
        best = Math.max(best, score);
        afterGcd = gcd(afterGcd, nums[i]);
        afterLcm = lcm(afterLcm, nums[i]);
    }
    return best;
}

function gcd(a, b) {
    while (b !== 0) {
        [a, b] = [b, a % b];
    }
    return a;
}

function lcm(a, b) {
    return (a / gcd(a, b)) * b;
}
