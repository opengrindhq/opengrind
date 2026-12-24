function reverseWords(s) {
    const reverse = (first, last) => {
        let lo = first, hi = last;
        while (lo < hi) {
            [s[lo], s[hi]] = [s[hi], s[lo]];
            lo++;
            hi--;
        }
    };
    const n = s.length;
    reverse(0, n - 1);
    let start = 0;
    for (let i = 0; i <= n; i++) {
        if (i === n || s[i] === " ") {
            const first = start, last = i - 1;
            reverse(first, last);
            start = i + 1;
        }
    }
}
