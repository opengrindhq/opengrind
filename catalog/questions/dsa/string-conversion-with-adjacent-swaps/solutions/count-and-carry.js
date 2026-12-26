function canConvert(a, b, k) {
    const countA = new Array(26).fill(0);
    const countB = new Array(26).fill(0);
    for (const ch of a) countA[ch.charCodeAt(0) - 97]++;
    for (const ch of b) countB[ch.charCodeAt(0) - 97]++;
    let raised = 0;
    for (let c = 0; c < 26; c++) {
        const need = countB[c];
        const have = countA[c] + raised;
        if (have < need) return false;
        const surplus = have - need;
        if (c === 25) return surplus === 0;
        if (surplus % k !== 0) return false;
        raised = surplus;
    }
    return true;
}
