function smallestEquivalentString(s1, s2, baseStr) {
    const parent = [];
    for (let i = 0; i < 26; i++) parent.push(i);
    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    for (let i = 0; i < s1.length; i++) {
        const ra = find(s1.charCodeAt(i) - 97);
        const rb = find(s2.charCodeAt(i) - 97);
        // The smaller letter always becomes the root, so each root is the smallest letter of its group.
        if (ra < rb) parent[rb] = ra;
        else parent[ra] = rb;
    }
    let out = "";
    for (const c of baseStr) out += String.fromCharCode(97 + find(c.charCodeAt(0) - 97));
    return out;
}
