function countSymmetricIntegers(low, high) {
    let count = 0;
    for (let num = low; num <= high; num++) {
        const s = num.toString();
        const len = s.length;
        if (len % 2 === 0) {
            const half = len / 2;
            let firstSum = 0;
            let secondSum = 0;
            for (let i = 0; i < half; i++) {
                firstSum += Number(s[i]);
                secondSum += Number(s[i + half]);
            }
            if (firstSum === secondSum) {
                count++;
            }
        }
    }
    return count;
}
