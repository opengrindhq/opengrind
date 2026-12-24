/**
 * @param {string[]} stickers
 * @param {string} target
 * @return {number}
 */
function minStickers(stickers, target) {
    const index = (ch) => ch.charCodeAt(0) - 97;
    const counts = stickers.map((sticker) => {
        const have = new Array(26).fill(0);
        for (const ch of sticker) have[index(ch)]++;
        return have;
    });

    // The letters still missing after one sticker, in sorted order.
    function cut(letters, have) {
        const need = new Array(26).fill(0);
        for (const ch of letters) need[index(ch)]++;
        let rest = "";
        for (let k = 0; k < 26; k++) {
            rest += String.fromCharCode(97 + k).repeat(Math.max(0, need[k] - have[k]));
        }
        return rest;
    }

    const memo = new Map(); // letters missing -> fewest stickers, or -1 if they can't be covered

    function fewest(remaining) {
        if (remaining === "") return 0;
        if (memo.has(remaining)) return memo.get(remaining);
        const first = remaining[0];
        let best = -1;
        // Some sticker in any answer supplies the first missing letter, so only those need trying.
        for (const have of counts) {
            if (have[index(first)] === 0) continue;
            const rest = cut(remaining, have);
            const after = fewest(rest); // stickers still needed after this one
            if (after !== -1) {
                const count = after + 1;
                if (best === -1 || count < best) best = count;
            }
        }
        memo.set(remaining, best);
        return best;
    }

    return fewest(target);
}
