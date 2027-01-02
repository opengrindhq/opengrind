/**
 * @param {string} num
 * @param {number} k
 * @return {number}
 */
function getMinSwaps(num, k) {
    // Make every arrangement once: put each digit into every gap of the shorter ones.
    let made = new Set(['']);
    for (const digit of num) {
        const grown = new Set();
        for (const part of made) {
            for (let p = 0; p <= part.length; p++) {
                grown.add(part.slice(0, p) + digit + part.slice(p));
            }
        }
        made = grown;
    }
    const order = [...made].sort();

    // The kth one that is larger than num.
    let target = '';
    let count = 0;
    for (const candidate of order) {
        if (candidate > num) count++;
        if (count === k) {
            target = candidate;
            break;
        }
    }

    // Everything one swap away, then two swaps away, until the target turns up.
    const layers = [[num]];
    const seen = new Set([num]);
    let swaps = 0;
    while (!layers[swaps].includes(target)) {
        const reached = [];
        for (const arrangement of layers[swaps]) {
            for (let p = 0; p + 1 < num.length; p++) {
                const swapped = arrangement.slice(0, p) + arrangement[p + 1] + arrangement[p] + arrangement.slice(p + 2);
                if (!seen.has(swapped)) {
                    seen.add(swapped);
                    reached.push(swapped);
                }
            }
        }
        layers.push(reached);
        swaps++;
    }
    return swaps;
}
