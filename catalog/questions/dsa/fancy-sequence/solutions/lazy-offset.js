// BigInt keeps the products exact; plain numbers lose precision above 2^53.
const MOD = 1000000007n;

function power(base, exp) {
    let result = 1n;
    base %= MOD;
    while (exp > 0n) {
        if (exp & 1n) result = result * base % MOD;
        base = base * base % MOD;
        exp >>= 1n;
    }
    return result;
}

class Fancy {
    constructor() {
        // A value reads as stored * mul + add, so changing the pair changes every value at once.
        this.stored = [];
        this.mul = 1n;
        this.add = 0n;
        this.invMul = 1n;
    }

    append(val) {
        const offset = ((BigInt(val) - this.add) % MOD + MOD) % MOD;  // undo the add first, then the multiply
        this.stored.push(offset * this.invMul % MOD);
    }

    addAll(inc) {
        this.add = (this.add + BigInt(inc)) % MOD;
    }

    multAll(m) {
        const big = BigInt(m);
        this.mul = this.mul * big % MOD;
        this.add = this.add * big % MOD;
        this.invMul = this.invMul * power(big, MOD - 2n) % MOD;
    }

    getIndex(idx) {
        if (idx >= this.stored.length) return -1;
        const raw = this.stored[idx] * this.mul + this.add;
        return Number(raw % MOD);
    }
}
