function wonderfulSubstrings(word) {
    const seen = new Array(1024).fill(0); // how many times each running set of odd letters came up
    seen[0] = 1; // the empty start, before the first letter
    let mask = 0; // one bit per letter: 1 when its count so far is odd
    let total = 0;
    for (const ch of word) {
        mask ^= 1 << (ch.charCodeAt(0) - 97);
        const same = seen[mask]; // starts that leave no odd letter
        let one_apart = 0; // starts that leave exactly one odd letter
        for (let bit = 0; bit < 10; bit++) {
            one_apart += seen[mask ^ (1 << bit)];
        }
        total += same + one_apart;
        seen[mask]++;
    }
    return total;
}
