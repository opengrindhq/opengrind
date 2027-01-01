function keypadSequence(sentence) {
    const keys = ["abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz"];
    const table = new Map();
    for (let k = 0; k < keys.length; k++) {
        const digit = String(k + 2);
        for (let place = 0; place < keys[k].length; place++) {
            const letter = keys[k][place];
            const presses = place + 1;
            table.set(letter, digit.repeat(presses));
        }
    }
    const out = [];
    for (const ch of sentence) {
        const typed = table.get(ch);
        out.push(typed);
    }
    return out.join("");
}
