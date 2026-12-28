function sumOfPower(nums, k) {
    const MOD = 1000000007;
    const n = nums.length;
    let answer = 0;
    // Bit i of outer says whether position i is in the subsequence. inner is a group picked from inside it.
    for (let outer = 0; outer < 2 ** n; outer++) {
        const found = []; // the groups inside outer that add up to k
        let inner = outer;
        while (inner > 0) {
            let total = 0;
            for (let i = 0; i < n; i++) {
                if ((inner >> i) & 1) total += nums[i];
            }
            if (total === k) found.push(inner);
            inner = (inner - 1) & outer; // the next group that uses only positions in outer
        }
        const power = found.length;
        answer = (answer + power) % MOD;
    }
    return answer;
}
