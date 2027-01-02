function magicalProductSum(m, k, nums) {
    const MOD = 1000000007n;
    const n = nums.length;
    const fact = [1n];
    for (let i = 1; i <= m; i++) fact.push(fact[i - 1] * BigInt(i));
    const counts = new Array(n).fill(0); // how many picks each position gets
    const carried = new Array(n).fill(0);
    const written = new Array(n).fill(0);
    let result = 0n;

    const weigh = () => {
        let orders = fact[m];
        let product = 1n;
        let ones = 0;
        let carry = 0;
        for (let position = 0; position < n; position++) {
            const c = counts[position];
            orders /= fact[c];
            for (let i = 0; i < c; i++) product = product * BigInt(nums[position]) % MOD;
            carried[position] = carry;
            const total = carry + c;
            written[position] = total & 1;
            ones += total & 1;
            carry = total >> 1;
        }
        // The carry past the last position is part of the sum too.
        for (let rest = carry; rest > 0; rest >>= 1) ones += rest & 1;
        const worth = ones === k ? orders * product % MOD : 0n;
        result = (result + worth) % MOD;
    };

    const split = (position, left) => {
        if (position === n - 1) {
            counts[position] = left;
            weigh();
            return;
        }
        for (let c = left; c >= 0; c--) {
            counts[position] = c;
            split(position + 1, left - c);
        }
    };

    split(0, m);
    return Number(result);
}
