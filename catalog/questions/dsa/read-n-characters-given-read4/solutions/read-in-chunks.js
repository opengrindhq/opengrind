class Solution {
    read(buf, n) {
        let total = 0;
        const chunk = ['', '', '', ''];
        while (total < n) {
            const count = read4(chunk);
            if (count === 0) break;
            const take = Math.min(count, n - total);
            for (let j = 0; j < take; j++) buf[total + j] = chunk[j];
            total += take;
        }
        return total;
    }
}
