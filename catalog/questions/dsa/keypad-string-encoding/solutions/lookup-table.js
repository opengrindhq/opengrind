function encodeKeypad(s) {
    const groups = ["abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz"];
    const digitOf = [];
    const pressOf = [];
    groups.forEach((letters, g) => {
        for (let p = 0; p < letters.length; p++) {
            const c = letters.charCodeAt(p) - 97;
            digitOf[c] = g + 2;
            pressOf[c] = p + 1;
        }
    });
    const out = [];
    let previous = -1;
    for (const ch of s) {
        if (ch === " ") continue;
        const c = ch.charCodeAt(0) - 97;
        if (digitOf[c] === previous) out.push("#");
        out.push(String(digitOf[c]).repeat(pressOf[c]));
        previous = digitOf[c];
    }
    return out.join("");
}
