function lengthAfterTransformations(s, t, nums) {
    const MOD = 1000000007;
    // counts[c]: how many of letter c the string holds now, with a as 0 and z as 25.
    let counts = new Array(26).fill(0);
    for (const ch of s) counts[ch.charCodeAt(0) - 97] += 1;
    for (let step = 1; step <= t; step++) {
        const before = counts;
        counts = new Array(26).fill(0);
        for (let letter = 0; letter < 26; letter++) {
            if (before[letter] === 0) continue;
            // Every copy of this letter adds one to each of its next nums[letter] letters.
            for (let k = 1; k <= nums[letter]; k++) {
                const next = (letter + k) % 26;
                counts[next] = (counts[next] + before[letter]) % MOD;
            }
        }
    }
    let total = 0;
    for (const count of counts) total = (total + count) % MOD;
    return total;
}
