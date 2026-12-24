/**
 * @param {string} start
 * @param {string} result
 * @return {boolean}
 */
function canTransform(start, result) {
    const seen = new Set([start]);
    const queue = [start];
    while (queue.length > 0) {
        const current = queue.shift();
        if (current === result) return true;
        for (let i = 0; i < current.length - 1; i++) {
            const pair = current.slice(i, i + 2);
            if (pair === 'XL' || pair === 'RX') {
                // Swap the two neighbours and remember the new string.
                const nxt = current.slice(0, i) + pair[1] + pair[0] + current.slice(i + 2);
                if (!seen.has(nxt)) {
                    seen.add(nxt);
                    queue.push(nxt);
                }
            }
        }
    }
    return false;
}
