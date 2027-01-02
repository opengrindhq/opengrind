function countLetters(s) {
    const freq = new Array(26).fill(0);
    let i = 0;
    const n = s.length;
    while (i < n) {
        let letter;
        if (i + 2 < n && s[i + 2] === '#') {
            letter = Number(s.slice(i, i + 2));
            i += 3;
        } else {
            letter = Number(s[i]);
            i += 1;
        }
        let times = 1;
        if (i < n && s[i] === '[') {
            const end = s.indexOf(']', i);
            times = Number(s.slice(i + 1, end));
            i = end + 1;
        }
        const spot = letter - 1;
        freq[spot] += times;
    }
    return freq;
}
