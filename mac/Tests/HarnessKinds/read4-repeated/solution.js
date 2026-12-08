class Solution {
    constructor() {
        this.left = [];
    }

    read(buf, n) {
        let i = 0;
        while (i < n) {
            if (this.left.length === 0) {
                const chunk = ['', '', '', ''];
                const count = read4(chunk);
                if (count === 0) break;
                this.left = chunk.slice(0, count);
            }
            buf[i++] = this.left.shift();
        }
        return i;
    }
}
