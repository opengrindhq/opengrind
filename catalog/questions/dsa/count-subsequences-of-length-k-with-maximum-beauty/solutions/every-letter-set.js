/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function countKSubsequencesWithMaxBeauty(s, k) {
    const MOD = 1000000007n;
    const counted = new Array(26).fill(0);
    for (const ch of s) counted[ch.charCodeAt(0) - 97]++;
    const freq = counted.filter((f) => f > 0);
    const distinct = freq.length;
    if (distinct < k) return 0;
    let best = 0;
    let total = 0n;
    // Every way to pick k different letters, starting with the first k.
    const picked = [];
    for (let i = 0; i < k; i++) picked.push(i);
    while (true) {
        let beauty = 0;
        let ways = 1n;
        for (const letter of picked) {
            const size = freq[letter];
            beauty += size;
            ways = ways * BigInt(size) % MOD; // this letter can sit at any of its positions
        }
        if (beauty > best) {
            best = beauty;
            total = ways;
        } else if (beauty === best) {
            total = (total + ways) % MOD;
        }
        // The next set: move the last letter that still can move, and restart the ones after it.
        let j = k - 1;
        while (j >= 0 && picked[j] === distinct - k + j) j--;
        if (j < 0) break;
        picked[j]++;
        for (let m = j + 1; m < k; m++) picked[m] = picked[m - 1] + 1;
    }
    return Number(total);
}
