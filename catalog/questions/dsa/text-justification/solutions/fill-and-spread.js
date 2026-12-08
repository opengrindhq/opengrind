function fullJustify(words, maxWidth) {
    const lines = [];
    let i = 0;
    while (i < words.length) {
        let end = i + 1;
        let length = words[i].length;
        while (end < words.length && length + 1 + words[end].length <= maxWidth) {
            length += 1 + words[end].length;
            end++;
        }
        const group = words.slice(i, end);
        if (end === words.length || group.length === 1) {
            const text = group.join(" ");
            lines.push(text + " ".repeat(maxWidth - text.length));
        } else {
            const gaps = group.length - 1;
            const letters = group.reduce((sum, word) => sum + word.length, 0);
            const spare = maxWidth - letters;
            const each = Math.floor(spare / gaps);
            const extra = spare % gaps;
            let line = "";
            for (let k = 0; k < gaps; k++) {
                line += group[k] + " ".repeat(each + (k < extra ? 1 : 0));
            }
            lines.push(line + group[gaps]);
        }
        i = end;
    }
    return lines;
}
