function keypadSequence(sentence) {
    const keys = ["abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz"];
    const out = [];
    for (const ch of sentence) {
        for (let k = 0; k < keys.length; k++) {
            const place = keys[k].indexOf(ch);
            if (place >= 0) {
                const digit = String(k + 2);
                const presses = place + 1;
                const typed = digit.repeat(presses);
                out.push(typed);
                break;
            }
        }
    }
    return out.join("");
}
