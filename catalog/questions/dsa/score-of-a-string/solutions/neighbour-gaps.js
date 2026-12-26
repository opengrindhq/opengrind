function scoreOfString(s) {
    let total = 0;
    for (let i = 1; i < s.length; i++) { // the first letter has no letter before it
        const before = s.charCodeAt(i - 1);
        const here = s.charCodeAt(i);
        const gap = Math.abs(here - before);
        total += gap;
    }
    return total;
}
