/**
 * @param {number[]} resistance
 * @return {number[]}
 */
function sumSmallerEarlier(resistance) {
    const MOD = 1000000007;
    const result = [];
    for (let i = 0; i < resistance.length; i++) {
        const x = resistance[i];
        let total = 0;
        for (let j = 0; j < i; j++) {
            if (resistance[j] < x) total += resistance[j];
        }
        result.push(total % MOD);
    }
    return result;
}
