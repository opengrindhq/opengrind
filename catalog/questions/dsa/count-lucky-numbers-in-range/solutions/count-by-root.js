function countLuckyNumbers(l, r) {
    const upTo = (n) => {
        if (n <= 0) return 0;
        let root = Math.floor(Math.sqrt(n));
        while (root * root > n) root--;
        while ((root + 1) * (root + 1) <= n) root++;
        const full = 3 * (root - 1); // every smaller root has all three of its lucky numbers
        let total = full;
        for (let k = 0; k < 3; k++) {
            const x = root * root + k * root;
            const counted = x <= n ? 1 : 0;
            total += counted;
        }
        return total;
    };

    const high = upTo(r);
    const low = upTo(l - 1);
    const answer = high - low;
    return answer;
}
