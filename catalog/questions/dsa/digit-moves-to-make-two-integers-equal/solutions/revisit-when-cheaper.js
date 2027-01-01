/**
 * @param {number} n
 * @param {number} m
 * @return {number}
 */
function minOperations(n, m) {
    const digits = String(n).length;
    let size = 1;
    for (let i = 0; i < digits; i++) size *= 10;
    const prime = new Array(size).fill(true);
    prime[0] = false;
    prime[1] = false;
    for (let p = 2; p * p < size; p++) {
        if (prime[p]) {
            for (let q = p * p; q < size; q += p) prime[q] = false;
        }
    }
    if (prime[n] || prime[m]) return -1;

    const best = new Array(size).fill(Infinity); // the least total found so far for each value
    best[n] = n;
    const queue = [n]; // values whose neighbours still need a look, in the order they were added
    for (let head = 0; head < queue.length; head++) {
        const value = queue[head];
        let unit = 1;
        for (let place = 0; place < digits; place++) {
            const digit = Math.floor(value / unit) % 10;
            for (const step of [1, -1]) {
                if (digit + step < 0 || digit + step > 9) continue;
                const next = value + step * unit;
                if (prime[next]) continue;
                const total = best[value] + next;
                // A total no lower than the target's can't lead to a cheaper route.
                if (total < best[next] && total < best[m]) {
                    best[next] = total;
                    if (next !== m) queue.push(next);
                }
            }
            unit *= 10;
        }
    }
    return best[m] === Infinity ? -1 : best[m];
}
