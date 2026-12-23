function decodeString(s) {
    const group = /([0-9]+)\[([a-z]*)\]/g; // a count, then brackets with only letters inside
    while (s.includes("[")) {
        let expanded = "";
        let done = 0;
        for (const found of s.matchAll(group)) {
            const start = found.index;
            const end = start + found[0].length;
            const times = Number(found[1]);
            const text = found[2];
            const copies = text.repeat(times);
            expanded += s.slice(done, start) + copies;
            done = end;
        }
        s = expanded + s.slice(done);
    }
    return s;
}
