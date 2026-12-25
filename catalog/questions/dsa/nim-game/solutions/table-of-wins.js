/**
 * @param {number} n
 * @return {boolean}
 */
function canWinNim(n) {
    const wins = [false]; // facing 0 stones: the other player just took the last one
    for (let pile = 1; pile <= n; pile++) {
        let win = false;
        for (let take = 1; take <= Math.min(pile, 3); take++) {
            const left = pile - take;
            if (!wins[left]) {
                win = true;
                break;
            }
        }
        wins.push(win);
    }
    return wins[n];
}
