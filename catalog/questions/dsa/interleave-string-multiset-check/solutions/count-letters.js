function multisetCheck(a, b, c) {
    const counts = new Array(26).fill(0);
    for (const ch of a + b) counts[ch.charCodeAt(0) - 65]++;
    for (const ch of c) counts[ch.charCodeAt(0) - 65]--;
    return counts.every(x => x === 0) ? 'YES' : 'NO';
}
