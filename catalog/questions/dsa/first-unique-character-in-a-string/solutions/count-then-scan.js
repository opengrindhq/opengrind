function firstUniqChar(s) {
    const counts = new Array(26).fill(0);  // one slot for each letter, a to z
    for (let i = 0; i < s.length; i++) {
        const slot = s.charCodeAt(i) - 97;
        counts[slot]++;
    }
    for (let i = 0; i < s.length; i++) {
        const slot = s.charCodeAt(i) - 97;
        if (counts[slot] === 1) {
            return i;  // the first position whose letter is there once
        }
    }
    return -1;
}
