function maxScore(nums) {
    const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));

    // The most the numbers still left can earn, when the next turn is `turn`.
    function best(remaining, turn) {
        let top = 0;
        for (let i = 0; i < remaining.length; i++) {
            for (let j = i + 1; j < remaining.length; j++) {
                const x = remaining[i], y = remaining[j];
                const rest = remaining.filter((_, k) => k !== i && k !== j);
                const common = gcd(x, y);
                const gain = turn * common;
                const later = best(rest, turn + 1);  // what the turns after this one earn
                const score = gain + later;
                top = Math.max(top, score);
            }
        }
        return top;
    }

    return best(nums, 1);
}
