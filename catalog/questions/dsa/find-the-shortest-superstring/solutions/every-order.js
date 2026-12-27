/**
 * @param {string[]} words
 * @return {string}
 */
function shortestSuperstring(words) {
    const n = words.length;
    // The longest end of a that is also the start of b. No word is a piece of another, so a full word never counts.
    const overlap = (a, b) => {
        for (let k = Math.min(a.length, b.length) - 1; k > 0; k--) {
            const same = a.endsWith(b.slice(0, k));
            if (same) return k;
        }
        return 0;
    };
    const ov = Array.from({ length: n }, (_, i) =>
        Array.from({ length: n }, (_, j) => (i === j ? 0 : overlap(words[i], words[j])))
    );
    const placed = new Array(n).fill(false);
    let best = null;

    // `count` words are placed, `last` is the one placed most recently, and they are glued into `text`.
    function place(count, last, text) {
        if (count === n) {
            if (best === null || text.length < best.length) best = text;
            return;
        }
        for (let nxt = 0; nxt < n; nxt++) {
            if (placed[nxt]) continue;
            placed[nxt] = true;
            const shared = last === -1 ? 0 : ov[last][nxt];
            place(count + 1, nxt, text + words[nxt].slice(shared));
            placed[nxt] = false;
        }
    }

    place(0, -1, "");
    return best;
}
