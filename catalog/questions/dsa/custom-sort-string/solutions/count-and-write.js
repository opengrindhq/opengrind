function customSortString(order, s) {
    const inOrder = new Set(order);
    const counts = {};
    for (const ch of order) counts[ch] = 0;
    for (const ch of s) counts[ch] = (counts[ch] || 0) + 1;
    const out = [];
    for (const ch of order) {
        const block = ch.repeat(counts[ch]); // empty when s has no copy of ch
        out.push(block);
    }
    // The last block holds every letter that order never mentions.
    const block = [...s].filter((ch) => !inOrder.has(ch)).join("");
    out.push(block);
    return out.join("");
}
