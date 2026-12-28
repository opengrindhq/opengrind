function lengthAfterTransformations(s, t, nums) {
    // BigInt keeps a product of two remainders exact.
    const MOD = 1000000007n;
    const zeros = () => new Array(26).fill(0n);
    // counts[c]: how many of letter c the string holds now, with a as 0 and z as 25.
    let counts = zeros();
    for (const ch of s) counts[ch.charCodeAt(0) - 97] += 1n;
    // table[c][d]: how many letters d one letter c turns into after `size` transformations.
    let table = [];
    for (let c = 0; c < 26; c++) {
        const row = zeros();
        for (let k = 1; k <= nums[c]; k++) row[(c + k) % 26] = 1n;
        table.push(row);
    }
    for (let bit = 0; 2 ** bit <= t; bit++) {
        const size = 2 ** bit;
        if (bit > 0) {
            // Twice as many transformations: half of them, then the other half.
            const half = table;
            table = half.map((halfway) => {
                const row = zeros();
                for (let mid = 0; mid < 26; mid++) {
                    if (halfway[mid] === 0n) continue;
                    for (let d = 0; d < 26; d++) row[d] = (row[d] + halfway[mid] * half[mid][d]) % MOD;
                }
                return row;
            });
        }
        const needed = t & size;
        if (needed) {
            const before = counts;
            counts = zeros();
            for (let letter = 0; letter < 26; letter++) {
                const many = before[letter];
                for (let d = 0; d < 26; d++) counts[d] = (counts[d] + many * table[letter][d]) % MOD;
            }
        }
    }
    let total = 0n;
    for (const count of counts) total = (total + count) % MOD;
    return Number(total);
}
