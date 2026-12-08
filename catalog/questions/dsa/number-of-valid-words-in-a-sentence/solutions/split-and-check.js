function countValidWords(sentence) {
    return sentence.split(" ").filter((token) => token !== "" && isValidWord(token)).length;
}

function isLower(ch) {
    return ch >= "a" && ch <= "z";
}

function isValidWord(token) {
    let hyphens = 0, marks = 0;
    for (let i = 0; i < token.length; i++) {
        const ch = token[i];
        if (ch >= "0" && ch <= "9") return false;
        if (ch === "-") {
            hyphens++;
            if (hyphens > 1 || i === 0 || i === token.length - 1) return false;
            if (!isLower(token[i - 1]) || !isLower(token[i + 1])) return false;
        } else if (ch === "!" || ch === "." || ch === ",") {
            marks++;
            if (marks > 1 || i !== token.length - 1) return false;
        }
    }
    return true;
}
