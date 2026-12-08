class CidrIterator {
    constructor(block) {
        const [ip, prefix] = block.split('/');
        let base = 0;
        for (const octet of ip.split('.')) base = base * 256 + Number(octet);
        const size = 2 ** (32 - Number(prefix));
        this.cur = Math.floor(base / size) * size;
        this.end = this.cur + size;
    }

    hasNext() {
        return this.cur < this.end;
    }

    next() {
        const v = this.cur++;
        return [Math.floor(v / 16777216) % 256, Math.floor(v / 65536) % 256, Math.floor(v / 256) % 256, v % 256].join('.');
    }
}
