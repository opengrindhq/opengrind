function maxLength(arr) {
    // Keep the words that repeat no letter, each with its letters as one flag per bit.
    const words = [];
    const flags = [];
    for (const w of arr) {
        let bits = 0;
        let ok = true;
        for (const ch of w) {
            const bit = 1 << (ch.charCodeAt(0) - "a".charCodeAt(0));
            if (bits & bit) {
                ok = false;
                break;
            }
            bits |= bit;
        }
        if (ok) {
            words.push(w);
            flags.push(bits);
        }
    }

    let best = 0;
    function search(start, used, total) {
        best = Math.max(best, total);
        for (let j = start; j < words.length; j++) {
            const bits = flags[j];
            const length = words[j].length;
            const joined = total + length;
            const clash = used & bits; // the letters this word shares with the words taken
            if (clash === 0) search(j + 1, used | bits, joined);
        }
    }
    search(0, 0, 0);
    return best;
}
