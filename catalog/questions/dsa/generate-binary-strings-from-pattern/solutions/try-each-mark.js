function expandPattern(pattern) {
    const chars = pattern.split('');
    const out = [];
    function go(i) {
        if (i === chars.length) {
            out.push(chars.join(''));
            return;
        }
        if (chars[i] === '?') {
            for (const digit of ['0', '1']) {
                chars[i] = digit;
                go(i + 1);
            }
            chars[i] = '?';
        } else {
            go(i + 1);
        }
    }
    go(0);
    return out;
}
