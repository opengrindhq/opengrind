function keypadSequence(sentence) {
    const keys = ["abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz"];
    let out = "";
    for (const ch of sentence) {
        for (let k = 0; k < keys.length; k++) {
            const pos = keys[k].indexOf(ch);
            if (pos >= 0) {
                out += String(k + 2).repeat(pos + 1);
                break;
            }
        }
    }
    return out;
}
