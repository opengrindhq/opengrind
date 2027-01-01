function countRearrangeable(text) {
    const counts = new Map([[0, 1]]); // how many times each set of odd letters came up; the empty start counts once
    let mask = 0; // one bit per letter: 1 when its count so far is odd
    let total = 0;
    for (const ch of text) {
        mask ^= 1 << (ch.charCodeAt(0) - 97);
        const same = counts.get(mask) || 0; // starts that leave no odd letter
        let one_apart = 0; // starts that leave exactly one odd letter
        for (let bit = 0; bit < 26; bit++) {
            one_apart += counts.get(mask ^ (1 << bit)) || 0;
        }
        total += same + one_apart;
        counts.set(mask, same + 1);
    }
    return total;
}
