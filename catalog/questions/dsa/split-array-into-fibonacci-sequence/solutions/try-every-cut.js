/**
 * @param {string} num
 * @return {number[]}
 */
function splitIntoFibonacci(num) {
    const LIMIT = 2147483648;  // 2^31
    const n = num.length;
    // Every way to place cuts in the n - 1 gaps between the digits, checked one at a time.
    // One bit per gap. A BigInt has room for a bit at every gap.
    for (let cuts = 0n; cuts < 1n << BigInt(n - 1); cuts++) {
        const pieces = [];
        let start = 0;
        for (let gap = 0; gap < n - 1; gap++) {
            if ((cuts >> BigInt(gap)) & 1n) {
                pieces.push(num.slice(start, gap + 1));
                start = gap + 1;
            }
        }
        pieces.push(num.slice(start));
        // Writing a piece as a number and back changes it only when it has a leading zero, or is far over the limit.
        if (pieces.some((piece) => piece !== String(Number(piece)) || Number(piece) >= LIMIT)) continue;
        const values = pieces.map(Number);
        let isChain = values.length >= 3;
        for (let i = 2; i < values.length; i++) {
            const x = values[i - 2], y = values[i - 1];
            const nxt = x + y;
            if (values[i] !== nxt) {
                isChain = false;
                break;
            }
        }
        if (isChain) return values;
    }
    return [];
}
