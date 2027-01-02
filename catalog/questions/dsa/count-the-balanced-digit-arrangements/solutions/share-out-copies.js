const MOD = 1000000007;

// a * b mod MOD, splitting b so that no product passes 2^53.
function mulmod(a, b) {
    const high = Math.floor(b / 65536), low = b % 65536;
    return (((a * high) % MOD) * 65536 + a * low) % MOD;
}

function powmod(base, exp) {
    let result = 1;
    base %= MOD;
    while (exp > 0) {
        if (exp % 2 === 1) result = mulmod(result, base);
        base = mulmod(base, base);
        exp = Math.floor(exp / 2);
    }
    return result;
}

function countBalancedPermutations(num) {
    const cnt = new Array(10).fill(0);
    for (const ch of num) cnt[ch.charCodeAt(0) - 48]++;
    let total = 0;
    for (let d = 0; d < 10; d++) total += d * cnt[d];
    if (total % 2 !== 0) return 0;
    const half = total / 2;
    const length = num.length;
    const evenSlots = Math.floor((length + 1) / 2), oddSlots = Math.floor(length / 2);

    const fact = [1], inv = [];
    for (let i = 1; i <= length; i++) fact.push(mulmod(fact[i - 1], i));
    for (let i = 0; i <= length; i++) inv.push(powmod(fact[i], MOD - 2));

    const kinds = [];
    for (let d = 0; d < 10; d++) if (cnt[d] > 0) kinds.push(d);
    const toEven = new Array(kinds.length).fill(0);  // copies of each digit sent to the even indices
    const toOdd = new Array(kinds.length).fill(0);   // the copies left for the odd indices

    function share(at, filled, evenSum) {
        if (at === kinds.length) {
            if (filled !== evenSlots || evenSum !== half) return 0;
            let evenOrders = fact[evenSlots], oddOrders = fact[oddSlots];
            for (let k = 0; k < kinds.length; k++) {
                evenOrders = mulmod(evenOrders, inv[toEven[k]]);
                oddOrders = mulmod(oddOrders, inv[toOdd[k]]);
            }
            return mulmod(evenOrders, oddOrders);
        }
        const d = kinds[at];
        let count = 0;
        for (let e = 0; e <= Math.min(cnt[d], evenSlots - filled); e++) {
            if (evenSum + d * e > half) break;
            toEven[at] = e;
            toOdd[at] = cnt[d] - e;
            count = (count + share(at + 1, filled + e, evenSum + d * e)) % MOD;
        }
        return count;
    }
    return share(0, 0, 0);
}
