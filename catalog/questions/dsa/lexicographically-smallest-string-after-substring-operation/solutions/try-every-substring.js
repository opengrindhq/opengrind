function smallestString(s) {
    let best = null;
    const n = s.length;
    for (let start = 0; start < n; start++) {
        let here = null; // the smallest string from a run that starts here
        for (let stop = start; stop < n; stop++) {
            const chars = s.split("");
            for (let k = start; k <= stop; k++) {
                chars[k] = chars[k] === "a" ? "z" : String.fromCharCode(chars[k].charCodeAt(0) - 1);
            }
            const candidate = chars.join("");
            if (here === null || candidate < here) here = candidate;
        }
        if (best === null || here < best) best = here;
    }
    return best;
}
