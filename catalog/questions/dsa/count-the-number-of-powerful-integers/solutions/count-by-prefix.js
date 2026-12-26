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
        // Even the ending on its own is above n.
        if (n < suffix) return 0;
        // The largest leading part that keeps the number at most n.
        // Round-off in the division can be off by one for large values, so correct it.
        let bound = Math.floor((n - suffix) / unit);
        if (bound * unit > n - suffix) bound--;
        if ((bound + 1) * unit <= n - suffix) bound++;
        const digits = String(bound);
        let total = 0;
        for (let i = 0; i < digits.length; i++) {
            const d = digits.charCodeAt(i) - 48;
            // A smaller allowed digit at this place leaves every later place free.
            const smaller = Math.min(width, d);
            let free = 1;
            for (let k = i + 1; k < digits.length; k++) free *= width;
            const added = smaller * free;
            total += added;
            if (d > limit) return total;
        }
        // Every digit of the bound is allowed, so the bound itself counts.
        total += 1;
        return total;
    };
    const high = countUpTo(finish);
    const low = countUpTo(start - 1);
    const answer = high - low;
    return answer;
}
