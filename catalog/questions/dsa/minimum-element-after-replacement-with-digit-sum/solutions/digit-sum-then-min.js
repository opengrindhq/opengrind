function minElement(nums) {
    let best = Infinity;
    for (let n of nums) {
        let total = 0;
        for (; n > 0; n = Math.floor(n / 10)) total += n % 10;
        best = Math.min(best, total);
    }
    return best;
}
