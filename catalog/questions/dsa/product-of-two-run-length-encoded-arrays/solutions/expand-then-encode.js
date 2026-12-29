function productRle(a, b) {
    const expand = (blocks) => {
        const values = [];
        for (const [v, f] of blocks) {
            for (let c = 0; c < f; c++) values.push(v);
        }
        return values;
    };
    const left = expand(a);
    const right = expand(b);
    const out = [];
    for (let k = 0; k < left.length; k++) {
        const p = left[k] * right[k];
        if (out.length && out[out.length - 1][0] === p) {
            out[out.length - 1][1]++;
        } else {
            out.push([p, 1]);
        }
    }
    return out;
}
