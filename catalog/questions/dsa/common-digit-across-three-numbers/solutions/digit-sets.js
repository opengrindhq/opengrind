function commonDigit(a, b, c) {
    const sa = new Set(String(a));
    const sb = new Set(String(b));
    const sc = new Set(String(c));
    for (const ch of sa) {
        if (sb.has(ch) && sc.has(ch)) return Number(ch);
    }
    return -1;
}
