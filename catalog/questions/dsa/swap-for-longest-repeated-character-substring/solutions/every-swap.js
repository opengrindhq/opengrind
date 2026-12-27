function maxRepOpt1(text) {
    const letters = [...text];
    const n = letters.length;
    let best = 0;
    for (let i = 0; i < n; i++) {
        const runs = new Array(n).fill(0); // runs[j]: the longest run after swapping positions i and j
        for (let j = i; j < n; j++) { // j === i leaves the text as it is
            [letters[i], letters[j]] = [letters[j], letters[i]];
            let length = 0;
            for (let at = 0; at < n; at++) {
                if (at > 0 && letters[at] === letters[at - 1]) length++;
                else length = 1;
                runs[j] = Math.max(runs[j], length);
            }
            [letters[i], letters[j]] = [letters[j], letters[i]]; // swap back
        }
        const top = Math.max(...runs);
        best = Math.max(best, top);
    }
    return best;
}
