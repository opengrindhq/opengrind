function minPalindromeGap(x) {
    const bits = x.toString(2);
    const n = bits.length;
    const half = Math.floor((n + 1) / 2);  // an odd length counts its middle bit here

    const mirrored = bits.split('');
    for (let i = 0; i < half; i++) {
        const partner = n - 1 - i;
        mirrored[partner] = mirrored[i];
    }
    let total = parseInt(mirrored.join(''), 2);
    if (total > x) return total - x;

    // Add one to the top half, from its last bit leftwards, and keep each partner equal.
    let place = half - 1;
    while (place >= 0 && mirrored[place] === '1') {
        mirrored[place] = mirrored[n - 1 - place] = '0';
        place--;
    }
    if (place < 0) return -1;  // the top half was all ones, so the carry has nowhere to go
    mirrored[place] = mirrored[n - 1 - place] = '1';
    total = parseInt(mirrored.join(''), 2);
    return total - x;
}
