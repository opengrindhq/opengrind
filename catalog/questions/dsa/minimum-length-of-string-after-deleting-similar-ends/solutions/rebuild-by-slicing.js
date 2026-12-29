function minimumLength(s) {
    while (true) {
        if (s.length < 2 || s[0] !== s[s.length - 1]) return s.length;
        const mark = s[0];
        if (count(s, mark) === s.length) return 0;
        let first = 0;
        while (s[first] === mark) first++;
        let last = s.length - 1;
        while (s[last] === mark) last--;
        s = s.slice(first, last + 1);
    }
}

function count(s, mark) {
    let same = 0;
    for (let i = 0; i < s.length; i++) {
        if (s[i] === mark) same++;
    }
    return same;
}
