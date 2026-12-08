class Solution {
    constructor() {
        this.chunk = [];
        this.at = 0;
    }

    read(buf, n) {
        let i = 0;
        while (i < n) {
            if (this.at === this.chunk.length) {
                const next = ['', '', '', ''];
                const count = read4(next);
                this.chunk = next.slice(0, count);
                this.at = 0;
                if (count === 0) break;
            }
            buf[i++] = this.chunk[this.at++];
        }
        return i;
    }
}
