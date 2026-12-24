function reverseWords(s) {
    const chars = s.split("");
    const n = chars.length;
    let start = 0;
    for (let i = 0; i <= n; i++) {
        // A space ends a word, and so does the end of the line.
        if (i === n || chars[i] === " ") {
            const end = i - 1;
            let lo = start, hi = end;
            while (lo < hi) {
                const first = chars[lo], last = chars[hi];
                chars[lo] = last;
                chars[hi] = first;
                lo++;
                hi--;
            }
            start = i + 1;
        }
    }
    return chars.join("");
}
