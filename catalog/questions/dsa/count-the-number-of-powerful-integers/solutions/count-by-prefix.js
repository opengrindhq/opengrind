/**
 * @param {number} start
 * @param {number} finish
 * @param {number} limit
 * @param {string} s
 * @return {number}
 */
function numberOfPowerfulInt(start, finish, limit, s) {
    const suffix = Number(s);
    const unit = 10 ** s.length;
    const width = limit + 1;
    const countUpTo = (n) => {
        if (n < suffix) return 0;
        // Round-off in the division can be off by one for large values, so correct it.
        let bound = Math.floor((n - suffix) / unit);
        if (bound * unit > n - suffix) bound--;
        if ((bound + 1) * unit <= n - suffix) bound++;
        const digits = String(bound);
        let total = 0;
        for (let i = 0; i < digits.length; i++) {
            const d = digits.charCodeAt(i) - 48;
            let weight = 1;
            for (let k = i + 1; k < digits.length; k++) weight *= width;
            total += Math.min(width, d) * weight;
            if (d > limit) return total;
        }
        return total + 1;
    };
    return countUpTo(finish) - countUpTo(start - 1);
}
