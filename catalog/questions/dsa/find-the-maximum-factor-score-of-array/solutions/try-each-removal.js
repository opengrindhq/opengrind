function maxScore(nums) {
    let best = factorScore(nums, -1);
    for (let i = 0; i < nums.length; i++) {
        best = Math.max(best, factorScore(nums, i));
    }
    return best;
}

// The factor score of the numbers, leaving out the one at index skip (-1 leaves out none).
function factorScore(nums, skip) {
    let g = 0, l = 1;
    for (let i = 0; i < nums.length; i++) {
        if (i === skip) continue;
        const x = nums[i];
        g = gcd(g, x);
        l = (l / gcd(l, x)) * x;
    }
    return g * l;
}

function gcd(a, b) {
    while (b !== 0) {
        [a, b] = [b, a % b];
    }
    return a;
}
