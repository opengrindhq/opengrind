function twosComplement(s) {
    const flipped = [];
    for (const bit of s) flipped.push(bit === '0' ? '1' : '0');
    const t = [...flipped];  // the answer starts as the flipped bits
    let i = t.length - 1;
    while (i >= 0 && t[i] === '1') {
        t[i] = '0';
        i--;
    }
    if (i >= 0) t[i] = '1';
    return t.join('');
}
