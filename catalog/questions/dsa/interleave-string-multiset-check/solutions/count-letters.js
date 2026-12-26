function multisetCheck(a, b, c) {
    const counts = new Array(26).fill(0); // one count for each letter, A to Z
    for (const ch of a + b) {
        const slot = ch.charCodeAt(0) - 65;
        counts[slot]++; // c must use one more of this letter
    }
    for (const ch of c) {
        const slot = ch.charCodeAt(0) - 65;
        counts[slot]--; // c uses one of this letter
    }
    return counts.every(x => x === 0) ? 'YES' : 'NO';
}
