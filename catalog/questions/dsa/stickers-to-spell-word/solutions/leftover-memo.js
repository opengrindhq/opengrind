/**
 * @param {string[]} stickers
 * @param {string} target
 * @return {number}
 */
function minStickers(stickers, target) {
    const counts = stickers.map((word) => {
        const c = new Array(26).fill(0);
        for (const ch of word) c[ch.charCodeAt(0) - 97]++;
        return c;
    });
    const memo = new Map();

    function fewest(remaining) {
        if (remaining === "") return 0;
        if (memo.has(remaining)) return memo.get(remaining);
        let best = -1;
        for (const c of counts) {
            if (c[remaining.charCodeAt(0) - 97] === 0) continue;
            const need = new Array(26).fill(0);
            for (const ch of remaining) need[ch.charCodeAt(0) - 97]++;
            let rest = "";
            for (let k = 0; k < 26; k++) {
                need[k] = Math.max(0, need[k] - c[k]);
                rest += String.fromCharCode(97 + k).repeat(need[k]);
            }
            const sub = fewest(rest);
            if (sub !== -1 && (best === -1 || sub + 1 < best)) best = sub + 1;
        }
        memo.set(remaining, best);
        return best;
    }

    return fewest(target);
}
