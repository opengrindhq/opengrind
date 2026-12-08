function countSymmetricIntegers(low, high) {
    let count = 0;
    for (let num = low; num <= high; num++) {
        const s = num.toString();
        const len = s.length;
        if (len % 2 === 0) {
            const half = len / 2;
            let sum1 = 0;
            let sum2 = 0;
            for (let i = 0; i < half; i++) {
                sum1 += Number(s[i]);
                sum2 += Number(s[i + half]);
            }
            if (sum1 === sum2) {
                count++;
            }
        }
    }
    return count;
}
