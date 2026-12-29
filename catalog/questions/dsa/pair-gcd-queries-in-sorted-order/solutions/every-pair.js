function gcdValues(nums, queries) {
    const ordered = [];
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            const g = gcd(nums[i], nums[j]);
            ordered.push(g);
        }
    }
    ordered.sort((a, b) => a - b);
    return queries.map((q) => ordered[q]);
}

function gcd(a, b) {
    while (b !== 0) {
        const left = a % b;
        a = b;
        b = left;
    }
    return a;
}
