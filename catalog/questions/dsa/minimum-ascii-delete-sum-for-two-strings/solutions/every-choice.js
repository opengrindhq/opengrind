/**
 * @param {string} s1
 * @param {string} s2
 * @return {number}
 */
function minimumDeleteSum(s1, s2) {
    // Walk big once, matching the letters of small in order.
    function inOrder(small, big) {
        let at = 0;
        for (const letter of big) {
            if (at < small.length && small[at] === letter) {
                at++;
            }
        }
        return at === small.length;
    }

    const m = s1.length;
    let total = 0;
    for (const c of s1 + s2) total += c.charCodeAt(0);
    let best = total;
    // Each bit of mask says whether that letter of s1 is kept.
    for (let mask = 0; mask < 2 ** m; mask++) {
        let kept = "";
        let worth = 0;
        for (let i = 0; i < m; i++) {
            if (Math.floor(mask / 2 ** i) % 2 === 1) {
                kept += s1[i];
                worth += s1.charCodeAt(i);
            }
        }
        // A kept letter is saved in both strings, so its value comes off the total twice.
        const cost = total - 2 * worth;
        const fits = inOrder(kept, s2);
        if (fits && cost < best) {
            best = cost;
        }
    }
    return best;
}
