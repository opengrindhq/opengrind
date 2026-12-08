/**
 * @param {string} num
 * @return {number[]}
 */
function splitIntoFibonacci(num) {
    const LIMIT = 2147483648;  // 2^31
    const n = num.length;
    for (let firstLen = 1; firstLen <= n; firstLen++) {
        if (firstLen > 1 && num[0] === "0") break;
        const first = Number(num.slice(0, firstLen));
        if (first >= LIMIT) break;
        for (let secondLen = 1; firstLen + secondLen <= n; secondLen++) {
            if (secondLen > 1 && num[firstLen] === "0") break;
            const second = Number(num.slice(firstLen, firstLen + secondLen));
            if (second >= LIMIT) break;
            const seq = [first, second];
            let pos = firstLen + secondLen;
            // The first two numbers force the rest of the chain. Keep going while the string agrees.
            while (pos < n) {
                const nxt = seq[seq.length - 1] + seq[seq.length - 2];
                if (nxt >= LIMIT) break;
                const text = String(nxt);
                if (!num.startsWith(text, pos)) break;
                seq.push(nxt);
                pos += text.length;
            }
            if (pos === n && seq.length >= 3) return seq;
        }
    }
    return [];
}
