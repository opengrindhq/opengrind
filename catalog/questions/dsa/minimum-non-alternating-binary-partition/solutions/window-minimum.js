/**
 * @param {string} s
 * @param {number} frame
 * @return {number}
 */
function minPieces(s, frame) {
    const n = s.length;
    const INF = 1000000000;
    const best = new Array(n + 1).fill(INF); // best[i]: the fewest pieces that cover the first i characters
    best[0] = 0;
    const waiting = []; // allowed starts still worth using, fewest pieces at the front
    let head = 0; // where the front of waiting is
    let latest = -1; // the latest allowed start: where the last equal pair begins
    let joined = -1; // the last start that has joined the deque
    for (let i = 1; i <= n; i++) {
        const last = i - 1; // the piece's last character
        if (last >= 1 && s[last - 1] === s[last]) latest = last - 1;
        while (joined < latest) {
            joined++;
            // The back needs as many pieces or more, and goes out of reach sooner.
            while (waiting.length > head && best[waiting[waiting.length - 1]] >= best[joined]) waiting.pop();
            waiting.push(joined);
        }
        const earliest = Math.max(0, i - frame); // any earlier start makes the piece too long
        while (head < waiting.length && waiting[head] < earliest) head++;
        if (head < waiting.length) {
            const source = waiting[head]; // the front needs the fewest pieces
            best[i] = best[source] + 1;
        }
    }
    return best[n] >= INF ? -1 : best[n];
}
