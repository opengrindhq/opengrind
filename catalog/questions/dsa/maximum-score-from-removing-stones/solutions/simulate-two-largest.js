/**
 * @param {number} a
 * @param {number} b
 * @param {number} c
 * @return {number}
 */
function maximumScore(a, b, c) {
    const piles = [a, b, c];
    let score = 0;
    while (true) {
        // The pile with the most stones left.
        let top = 0;
        for (let pile = 1; pile < 3; pile++) {
            if (piles[pile] > piles[top]) top = pile;
        }
        // The larger of the other two piles.
        let other = top === 0 ? 1 : 0;
        for (let pile = 0; pile < 3; pile++) {
            if (pile !== top && piles[pile] > piles[other]) other = pile;
        }
        // Fewer than two piles still have stones.
        if (piles[other] <= 0) break;
        piles[top]--;
        piles[other]--;
        score++;
    }
    return score;
}
