function countSequences(length, values, changes) {
    const MOD = 998244353n;
    if (changes > length - 1) return 0;
    const others = BigInt(values - 1); // the values a changed element can take
    // counts[used] = sequences up to this position with exactly `used` changes.
    let counts = new Array(changes + 1).fill(0n);
    counts[0] = BigInt(values) % MOD;
    for (let position = 1; position < length; position++) {
        const following = new Array(changes + 1).fill(0n);
        for (let used = 0; used <= changes; used++) {
            const same = counts[used]; // repeat the last value
            const before = used > 0 ? counts[used - 1] : 0n;
            const switched = before * others % MOD; // change to another value
            const ways = (same + switched) % MOD;
            following[used] = ways;
        }
        counts = following;
    }
    return Number(counts[changes]);
}
