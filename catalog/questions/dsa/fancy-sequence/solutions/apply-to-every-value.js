// The largest product is about 10^9 times 100, far below 2^53, so plain numbers stay exact.
const MOD = 1000000007;

class Fancy {
    constructor() {
        this.values = [];
    }

    append(val) {
        this.values.push(val);
    }

    addAll(inc) {
        for (let i = 0; i < this.values.length; i++) this.values[i] = (this.values[i] + inc) % MOD;
    }

    multAll(m) {
        for (let i = 0; i < this.values.length; i++) this.values[i] = this.values[i] * m % MOD;
    }

    getIndex(idx) {
        return idx < this.values.length ? this.values[idx] : -1;
    }
}
