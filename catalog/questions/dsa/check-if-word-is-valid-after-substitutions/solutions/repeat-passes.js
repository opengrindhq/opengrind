function isValid(s) {
    let changed = true;
    while (changed && s.length > 0) {
        changed = false;
        const out = [];
        let i = 0;
        while (i < s.length) {
            if (s.startsWith("abc", i)) {
                i += 3;
                changed = true;
            } else {
                out.push(s[i]);
                i += 1;
            }
        }
        s = out.join("");
    }
    return s === "";
}
