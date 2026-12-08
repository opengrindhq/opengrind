/**
 * @param {string} pressedKeys
 * @return {number}
 */
function countTexts(pressedKeys) {
    const MOD = 1000000007;
    const n = pressedKeys.length;
    let answer = 1;
    let i = 0;
    while (i < n) {
        // One run of the same key. Runs of different keys never share a letter, so their counts multiply.
        let j = i;
        while (j < n && pressedKeys[j] === pressedKeys[i]) j++;
        const longest = (pressedKeys[i] === '7' || pressedKeys[i] === '9') ? 4 : 3;
        const run = j - i;
        // ways[t]: the ways to spell the first t presses of this run as whole letters.
        const ways = new Array(run + 1).fill(0);
        ways[0] = 1;
        for (let t = 1; t <= run; t++) {
            for (let length = 1; length <= Math.min(longest, t); length++) {
                ways[t] += ways[t - length];
            }
            ways[t] %= MOD;
        }
        // The product can pass 2^53, so multiply with BigInt.
        answer = Number(BigInt(answer) * BigInt(ways[run]) % BigInt(MOD));
        i = j;
    }
    return answer;
}
