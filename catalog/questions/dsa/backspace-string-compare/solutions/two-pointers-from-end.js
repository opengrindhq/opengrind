function backspaceCompare(s, t) {
    const keptIndex = (text, pos) => {
        let skip = 0;
        while (pos >= 0) {
            const ch = text[pos];
            if (ch === "#") skip++;
            else if (skip > 0) skip--;
            else break;
            pos--;
        }
        return pos;
    };
    let i = s.length - 1, j = t.length - 1;
    while (true) {
        i = keptIndex(s, i);
        j = keptIndex(t, j);
        if (i < 0 || j < 0) return i < 0 && j < 0;
        if (s[i] !== t[j]) return false;
        i--;
        j--;
    }
}
