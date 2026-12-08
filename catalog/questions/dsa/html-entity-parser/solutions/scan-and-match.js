/**
 * @param {string} text
 * @return {string}
 */
function entityParser(text) {
    const codes = new Map([
        ["&quot;", '"'], ["&apos;", "'"], ["&amp;", "&"],
        ["&gt;", ">"], ["&lt;", "<"], ["&frasl;", "/"],
    ]);
    const out = [];
    let i = 0;
    while (i < text.length) {
        let matched = false;
        if (text[i] === "&") {
            for (let size = 4; size <= 7 && !matched; size++) {
                const piece = text.slice(i, i + size);
                if (codes.has(piece)) {
                    out.push(codes.get(piece));
                    i += size;
                    matched = true;
                }
            }
        }
        if (!matched) {
            out.push(text[i]);
            i++;
        }
    }
    return out.join("");
}
