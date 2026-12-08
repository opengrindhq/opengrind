function customSortString(order, s) {
    const counts = new Array(26).fill(0);
    const inOrder = new Array(26).fill(false);
    for (const c of order) inOrder[c.charCodeAt(0) - 97] = true;
    for (const c of s) counts[c.charCodeAt(0) - 97]++;
    let out = "";
    for (const c of order) out += c.repeat(counts[c.charCodeAt(0) - 97]);
    for (const c of s) {
        if (!inOrder[c.charCodeAt(0) - 97]) out += c;
    }
    return out;
}
