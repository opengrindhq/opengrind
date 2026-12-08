function smallestPrefixWithKPrimes(queries) {
    let limit = 1;
    for (const q of queries) limit = Math.max(limit, q[1]);
    const composite = new Uint8Array(limit + 1);
    composite[0] = 1;
    composite[1] = 1;
    for (let i = 2; i * i <= limit; i++)
        if (!composite[i])
            for (let j = i * i; j <= limit; j += i) composite[j] = 1;
    const count = new Int32Array(limit + 1);
    for (let x = 1; x <= limit; x++) count[x] = count[x - 1] + (composite[x] ? 0 : 1);
    const lowerBound = (target) => {
        let lo = 0, hi = count.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (count[mid] < target) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    };
    return queries.map(([a, b, k]) => {
        const target = count[a - 1] + k;
        return target > count[b] ? -1 : lowerBound(target);
    });
}
