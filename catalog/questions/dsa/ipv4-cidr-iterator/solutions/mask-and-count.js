class CidrIterator {
    constructor(block) {
        const [ip, prefix] = block.split('/');
        let base = 0;
        for (const octet of ip.split('.')) base = base * 256 + Number(octet);  // each octet is the next 8 bits
        const hostBits = 32 - Number(prefix);
        const size = 2 ** hostBits;
        // & works on signed 32-bit numbers here, so clear the host bits by rounding down to a multiple of size.
        const first = Math.floor(base / size) * size;
        this.cur = first;
        this.end = first + size;  // one past the last address
    }

    hasNext() {
        return this.cur < this.end;
    }

    next() {
        const address = this.cur++;
        return [Math.floor(address / 16777216), Math.floor(address / 65536) % 256, Math.floor(address / 256) % 256, address % 256].join('.');
    }
}
