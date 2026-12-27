function ipToCidr(start, n) {
    let cur = 0;
    for (const part of start.split('.')) cur = cur * 256 + Number(part);
    const out = [];
    while (n > 0) {
        // Bitwise operators here keep only 32 bits, so the lowest 1 of cur is found by doubling.
        let aligned = cur === 0 ? 2 ** 32 : 1;
        while (cur !== 0 && cur % (aligned * 2) === 0) aligned *= 2;
        let size = aligned;
        while (size > n) size /= 2;
        let k = 0;
        while (2 ** (k + 1) <= size) k++;
        out.push(`${Math.floor(cur / 16777216)}.${Math.floor(cur / 65536) % 256}.${Math.floor(cur / 256) % 256}.${cur % 256}/${32 - k}`);
        cur += size;
        n -= size;
    }
    return out;
}
