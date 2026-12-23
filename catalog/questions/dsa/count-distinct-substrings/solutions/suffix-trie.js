function countDistinctSubstrings(s) {
    const root = {};
    let count = 0;
    for (let start = 0; start < s.length; start++) {
        let node = root;
        for (let i = start; i < s.length; i++) {
            const ch = s[i];
            let child = node[ch];
            if (child === undefined) {
                count++; // a new node is a substring not seen before
                child = {};
                node[ch] = child;
            }
            node = child;
        }
    }
    return count + 1; // the root is the empty substring
}
