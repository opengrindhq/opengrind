function decodeString(s) {
    const saved = [];
    let text = "";
    let count = 0;
    for (const ch of s) {
        if (ch >= "0" && ch <= "9") {
            count = count * 10 + (ch.charCodeAt(0) - 48);
        } else if (ch === "[") {
            saved.push([text, count]);
            text = "";
            count = 0;
        } else if (ch === "]") {
            const [outer, times] = saved.pop();
            text = outer + text.repeat(times);
        } else {
            text += ch;
        }
    }
    return text;
}
