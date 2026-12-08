function canConvert(a, b, k) {
    const countA = new Array(26).fill(0);
    const countB = new Array(26).fill(0);
    for (const ch of a) countA[ch.charCodeAt(0) - 97]++;
    for (const ch of b) countB[ch.charCodeAt(0) - 97]++;
    let carry = 0;
    for (let c = 0; c < 26; c++) {
        const avail = countA[c] + carry;
        if (avail < countB[c]) return false;
        const excess = avail - countB[c];
        if (c === 25) return excess === 0;
        if (excess % k !== 0) return false;
        carry = excess;
    }
    return true;
}
