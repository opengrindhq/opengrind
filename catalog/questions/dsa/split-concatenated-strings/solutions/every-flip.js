function splitLoopMax(strings) {
    const rev = (s) => s.split('').reverse().join('');
    const n = strings.length;
    let best = '';
    // Reading flips in binary, digit k says whether piece k is flipped.
    for (let flips = 0; flips < 2 ** n; flips++) {
        let loop = '';
        for (let k = 0; k < n; k++) {
            const flipped = Math.floor(flips / 2 ** k) % 2 === 1;
            loop += flipped ? rev(strings[k]) : strings[k];
        }
        // The largest line from this ring: every cut, read both ways round.
        let top = '';
        for (const text of [loop, rev(loop)]) {
            for (let j = 0; j < text.length; j++) {
                const cand = text.slice(j) + text.slice(0, j);
                if (cand > top) top = cand;
            }
        }
        if (top > best) best = top;
    }
    return best;
}
