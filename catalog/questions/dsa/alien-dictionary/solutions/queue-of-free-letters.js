function alienOrder(words, k) {
    const has = Array.from({ length: k }, () => new Array(k).fill(false));
    const indeg = new Array(k).fill(0);
    for (let w = 0; w + 1 < words.length; w++) {
        const a = words[w], b = words[w + 1];
        let differs = false;
        for (let i = 0; i < a.length && i < b.length; i++) {
            if (a[i] !== b[i]) {
                const u = a.charCodeAt(i) - 97, v = b.charCodeAt(i) - 97;
                if (!has[u][v]) {
                    has[u][v] = true;
                    indeg[v]++;
                }
                differs = true;
                break;
            }
        }
        if (!differs && a.length > b.length) {
            return "";
        }
    }
    const ready = [];
    for (let c = 0; c < k; c++) {
        if (indeg[c] === 0) ready.push(c);
    }
    let out = "";
    while (ready.length > 0) {
        const c = ready.pop();
        out += String.fromCharCode(97 + c);
        for (let d = 0; d < k; d++) {
            if (has[c][d]) {
                indeg[d]--;
                if (indeg[d] === 0) ready.push(d);
            }
        }
    }
    return out.length === k ? out : "";
}
