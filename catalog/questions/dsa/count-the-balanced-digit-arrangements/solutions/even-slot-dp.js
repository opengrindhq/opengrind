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

    // ways[j][s]: weight of choosing j digits for even indices with sum s, over the digit values so far.
    let ways = Array.from({ length: evenSlots + 1 }, () => new Array(half + 1).fill(0));
    ways[0][0] = 1;
    for (const d of kinds) {
        const nxt = Array.from({ length: evenSlots + 1 }, () => new Array(half + 1).fill(0));
        for (let j = 0; j <= evenSlots; j++) {
            for (let s = 0; s <= half; s++) {
                const v = ways[j][s];
                if (v === 0) continue;
                for (let e = 0; e <= Math.min(cnt[d], evenSlots - j); e++) {
                    if (s + d * e > half) break;
                    const w = mulmod(mulmod(v, inv[e]), inv[cnt[d] - e]);
                    nxt[j + e][s + d * e] = (nxt[j + e][s + d * e] + w) % MOD;
                }
            }
        }
        ways = nxt;
    }
    return mulmod(mulmod(ways[evenSlots][half], fact[evenSlots]), fact[oddSlots]);
}
