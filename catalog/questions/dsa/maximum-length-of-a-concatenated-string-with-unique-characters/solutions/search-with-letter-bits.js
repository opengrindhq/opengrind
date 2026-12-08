function maxLength(arr) {
    const words = [];
    for (const w of arr) {
        let bits = 0;
        let ok = true;
        for (const ch of w) {
            const bit = 1 << (ch.charCodeAt(0) - 97);
            if (bits & bit) {
                ok = false;
                break;
            }
            bits |= bit;
        }
        if (ok) words.push([bits, w.length]);
    }

    let best = 0;
    function search(start, used, total) {
        best = Math.max(best, total);
        for (let j = start; j < words.length; j++) {
            if ((used & words[j][0]) === 0) {
                search(j + 1, used | words[j][0], total + words[j][1]);
            }
        }
    }
    search(0, 0, 0);
    return best;
}
