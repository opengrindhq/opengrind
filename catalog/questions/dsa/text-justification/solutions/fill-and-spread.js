function fullJustify(words, maxWidth) {
    const lines = [];
    let i = 0;
    while (i < words.length) {
        // Take words while the next one, and the space before it, still fit.
        let end = i + 1;
        let length = words[i].length;
        while (end < words.length) {
            const need = length + 1 + words[end].length;
            if (need > maxWidth) {
                break;
            }
            length = need;
            end++;
        }
        const gaps = end - i - 1;
        if (end === words.length || gaps === 0) {
            const text = words.slice(i, end).join(" ");
            lines.push(text + " ".repeat(maxWidth - text.length));
        } else {
            let letters = 0;
            for (let k = i; k < end; k++) {
                letters += words[k].length;
            }
            const spare = maxWidth - letters;
            const each = Math.floor(spare / gaps);
            const extra = spare % gaps;
            let line = words[i];
            for (let k = 0; k < gaps; k++) {
                // The first `extra` gaps, counting from the left, take one more space.
                const bonus = k < extra ? 1 : 0;
                const spaces = each + bonus;
                line += " ".repeat(spaces) + words[i + k + 1];
            }
            lines.push(line);
        }
        i = end;
    }
    return lines;
}
