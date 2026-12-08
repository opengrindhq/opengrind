function sumOfFactors(nums) {
    const result = [];
    for (const x of nums) {
        let total = 0;
        for (let d = 1; d * d <= x; d++) {
            if (x % d === 0) {
                total += d;
                if (d !== x / d) total += x / d;
            }
        }
        result.push(total);
    }
    return result;
}
