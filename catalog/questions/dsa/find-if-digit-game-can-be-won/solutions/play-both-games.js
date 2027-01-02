/**
 * @param {number[]} nums
 * @return {boolean}
 */
function canAliceWin(nums) {
    let canWin = false;
    for (const takesSingles of [true, false]) {  // one game for each choice Alice has
        let alice = 0, bob = 0;
        for (const x of nums) {
            const isSingle = x < 10;
            if (isSingle === takesSingles) {
                alice += x;
            } else {
                bob += x;
            }
        }
        if (alice > bob) {
            canWin = true;
        }
    }
    return canWin;
}
