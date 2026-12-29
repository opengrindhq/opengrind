function flip(text, start, k) {
    const letters = text.split('');
    for (let j = start; j < start + k; j++) letters[j] = letters[j] === '0' ? '1' : '0';
    return letters.join('');
}

function countReachable(s, k) {
    const MOD = 1000000007;
    const windows = s.length - k + 1;
    let reached = [s];
    for (let start = 0; start < windows; start++) {
        // No flipped string is in the list already, so none needs a check.
        const flipped = reached.map(text => flip(text, start, k));
        reached = reached.concat(flipped);
    }
    return reached.length % MOD;
}
