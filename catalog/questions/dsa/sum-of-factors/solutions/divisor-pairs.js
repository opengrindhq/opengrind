function sumOfFactors(nums) {
    const result = [];
    for (const x of nums) {
        let total = 0;
        for (let d = 1; d * d <= x; d++) {
            const remainder = x % d;
            if (remainder === 0) {
                const partner = x / d;
                total += d;
                if (d !== partner) total += partner;
            }
        }
        result.push(total);
    }
    return result;
}
