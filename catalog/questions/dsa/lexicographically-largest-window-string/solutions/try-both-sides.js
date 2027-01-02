function largestWindowString(s) {
    // Largest string that can be built from a window that isn't empty.
    const best = (window) => {
        let top = window[0];
        for (const letter of window) if (letter > top) top = letter;
        let result = "";
        for (let i = 0; i < window.length; i++) {
            if (window[i] !== top) continue;
            let rest = "";
            for (const side of ["left", "right"]) {
                const kept = side === "left" ? window.slice(0, i) : window.slice(i + 1);
                if (kept === "") continue;
                const built = best(kept);
                if (built > rest) rest = built;
            }
            const candidate = top + rest;
            if (candidate > result) result = candidate;
        }
        return result;
    };
    const answer = s === "" ? "" : best(s);
    return answer;
}
