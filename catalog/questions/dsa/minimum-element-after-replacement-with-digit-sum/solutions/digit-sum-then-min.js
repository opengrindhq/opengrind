function minElement(nums) {
    let best = Infinity;
    for (const x of nums) {
        let total = 0;
        let rest = x;
        while (rest > 0) {
            const digit = rest % 10;
            total += digit;
            rest = Math.floor(rest / 10);
        }
        best = Math.min(best, total);
    }
    return best;
}
