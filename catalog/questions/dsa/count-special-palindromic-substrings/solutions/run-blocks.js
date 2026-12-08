function countSpecialPalindromes(s) {
    const chars = [];
    const lens = [];
    for (const c of s) {
        if (chars.length > 0 && chars[chars.length - 1] === c) {
            lens[lens.length - 1]++;
        } else {
            chars.push(c);
            lens.push(1);
        }
    }
    let total = 0;
    for (const n of lens) total += n * (n - 1) / 2;
    for (let j = 1; j + 1 < chars.length; j++) {
        if (lens[j] === 1 && chars[j - 1] === chars[j + 1]) {
            total += Math.min(lens[j - 1], lens[j + 1]);
        }
    }
    return total;
}
