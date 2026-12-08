function reverseWords(s) {
    const chars = s.split("");
    let start = 0;
    for (let i = 0; i <= chars.length; i++) {
        if (i === chars.length || chars[i] === " ") {
            let lo = start, hi = i - 1;
            while (lo < hi) {
                const tmp = chars[lo];
                chars[lo] = chars[hi];
                chars[hi] = tmp;
                lo++;
                hi--;
            }
            start = i + 1;
        }
    }
    return chars.join("");
}
