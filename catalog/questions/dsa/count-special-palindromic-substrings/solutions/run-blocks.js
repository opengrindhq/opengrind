function countSpecialPalindromes(s) {
    const chars = []; // the letter of each block
    const lens = []; // the length of each block
    for (const c of s) {
        if (chars.length > 0 && chars[chars.length - 1] === c) {
            lens[lens.length - 1]++;
        } else {
            chars.push(c);
            lens.push(1);
        }
    }
    let same = 0; // substrings of one repeated letter
    // Pick a start and a later end inside one block.
    for (let k = 0; k < lens.length; k++) {
        const own = lens[k] * (lens[k] - 1) / 2;
        same += own;
    }
    let total = same;
    // A different middle letter must be a block of one.
    for (let j = 1; j + 1 < lens.length; j++) {
        const before = j - 1;
        const after = j + 1;
        let grow = 0;
        if (lens[j] === 1 && chars[before] === chars[after]) {
            grow = Math.min(lens[before], lens[after]);
        }
        total += grow;
    }
    return total;
}
