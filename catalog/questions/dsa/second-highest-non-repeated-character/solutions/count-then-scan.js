function secondHighestNonRepeated(s) {
    const counts = new Array(26).fill(0);
    for (const ch of s) {
        counts[ch.charCodeAt(0) - 97]++;
    }
    let found = 0;
    for (let i = 25; i >= 0; i--) {
        if (counts[i] === 1) {
            found++;
            if (found === 2) {
                return String.fromCharCode(97 + i);
            }
        }
    }
    return "";
}
