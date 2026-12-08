function ipToCidr(start, n) {
    let cur = 0;
    for (const part of start.split('.')) cur = cur * 256 + Number(part);
    const out = [];
    while (n > 0) {
        let size = 1;
        while (size * 2 <= n && cur % (size * 2) === 0) size *= 2;
        let k = 0;
        while (2 ** (k + 1) <= size) k++;
        out.push(`${Math.floor(cur / 16777216)}.${Math.floor(cur / 65536) % 256}.${Math.floor(cur / 256) % 256}.${cur % 256}/${32 - k}`);
        cur += size;
        n -= size;
    }
    return out;
}
