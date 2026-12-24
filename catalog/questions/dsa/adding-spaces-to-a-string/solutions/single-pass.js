function addSpaces(s, spaces) {
    const result = [];
    let p = 0;
    for (let i = 0; i < s.length; i++) {
        const ch = s[i];
        if (p < spaces.length && spaces[p] === i) {
            result.push(" ");
            p++;
        }
        result.push(ch);
    }
    return result.join("");
}
