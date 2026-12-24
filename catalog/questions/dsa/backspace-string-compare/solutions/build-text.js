function backspaceCompare(s, t) {
    const typed = (text) => {
        const out = [];
        for (const ch of text) {
            if (ch === "#") {
                if (out.length > 0) out.pop();
            } else {
                out.push(ch);
            }
        }
        return out.join("");
    };
    const left_s = typed(s);
    const left_t = typed(t);
    return left_s === left_t;
}
