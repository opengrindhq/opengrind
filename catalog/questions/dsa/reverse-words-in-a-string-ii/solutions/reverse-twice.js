function reverseWords(s) {
    const reverse = (lo, hi) => {
        while (lo < hi) {
            [s[lo], s[hi]] = [s[hi], s[lo]];
            lo++;
            hi--;
        }
    };
    reverse(0, s.length - 1);
    let start = 0;
    for (let i = 0; i <= s.length; i++) {
        if (i === s.length || s[i] === " ") {
            reverse(start, i - 1);
            start = i + 1;
        }
    }
}
