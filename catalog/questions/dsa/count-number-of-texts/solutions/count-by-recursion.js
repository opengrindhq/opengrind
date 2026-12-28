/**
 * @param {string} pressedKeys
 * @return {number}
 */
function countTexts(pressedKeys) {
    const MOD = 1000000007;
    const n = pressedKeys.length;
    // The messages that the presses from start to the end can spell.
    function ways(start) {
        if (start === n) {
            return 1;  // nothing is left: the message is finished, which is one way
        }
        const longest = (pressedKeys[start] === '7' || pressedKeys[start] === '9') ? 4 : 3;
        let total = 0;
        for (let length = 1; length <= longest; length++) {
            const end = start + length;
            if (end > n || pressedKeys[end - 1] !== pressedKeys[start]) {
                break;  // no more presses of this key
            }
            const letter = pressedKeys.slice(start, end);  // the presses that make the first letter
            const rest = ways(end);  // the messages the presses after it can spell
            total += rest;
        }
        const count = total % MOD;
        return count;
    }
    return ways(0);
}
