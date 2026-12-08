function addSpaces(s, spaces) {
    const out = [];
    let p = 0;
    for (let i = 0; i < s.length; i++) {
        if (p < spaces.length && spaces[p] === i) {
            out.push(" ");
            p++;
        }
        out.push(s[i]);
    }
    return out.join("");
}
