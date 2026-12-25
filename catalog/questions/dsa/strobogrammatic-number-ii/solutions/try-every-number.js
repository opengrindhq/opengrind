/**
 * @param {number} n
 * @return {string[]}
 */
function findStrobogrammatic(n) {
    const turn = {"0": "0", "1": "1", "6": "9", "8": "8", "9": "6"};
    const result = [];
    // Tries every number of up to n digits, then keeps the ones that read the same turned.
    for (let k = 0; k < 10 ** n; k++) {
        const s = String(k).padStart(n, "0");
        let same = n === 1 || s[0] !== "0";
        for (let i = 0; i < n && same; i++) same = turn[s[i]] === s[n - 1 - i];
        if (same) result.push(s);
    }
    return result;
}
