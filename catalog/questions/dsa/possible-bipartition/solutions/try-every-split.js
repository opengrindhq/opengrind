/**
 * @param {number} n
 * @param {number[][]} dislikes
 * @return {boolean}
 */
function possibleBipartition(n, dislikes) {
    const splits = 1n << BigInt(n);
    // Bit i of the mask says which group person i + 1 is in. Try every split.
    for (let mask = 0n; mask < splits; mask++) {
        // People are numbered from 1, so place 0 is not used.
        const group = [0];
        for (let i = 0; i < n; i++) {
            group.push(Number((mask >> BigInt(i)) & 1n));
        }
        // The first dislike with both people in one group, if there is one.
        let clash = null;
        for (const pair of dislikes) {
            if (group[pair[0]] === group[pair[1]]) {
                clash = pair;
                break;
            }
        }
        if (clash === null) {
            return true;
        }
    }
    return false;
}
