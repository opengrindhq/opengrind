function countGoodIntegers(n, k) {
    const factorial = [1];
    for (let i = 1; i <= 10; i++) factorial[i] = factorial[i - 1] * i;
    const arrangements = (counts) => {
        let total = 0;
        for (const c of counts) total += c;
        let result = factorial[total];
        for (const c of counts) result /= factorial[c];
        return result;
    };
    const half = Math.floor((n + 1) / 2);
    const low = 10 ** (half - 1);
    const high = 10 ** half;
    const patterns = new Set();
    for (let first = low; first < high; first++) {
        const s = String(first);
        const head = n % 2 === 1 ? s.slice(0, -1) : s;
        const palindrome = s + head.split('').reverse().join('');
        if (Number(palindrome) % k === 0) {
            const counts = new Array(10).fill(0);
            for (const ch of palindrome) counts[Number(ch)]++;
            patterns.add(counts.join(','));
        }
    }
    let total = 0;
    for (const key of patterns) {
        const counts = key.split(',').map(Number);
        total += arrangements(counts);
        if (counts[0] > 0) {
            counts[0]--;
            total -= arrangements(counts);
        }
    }
    return total;
}
