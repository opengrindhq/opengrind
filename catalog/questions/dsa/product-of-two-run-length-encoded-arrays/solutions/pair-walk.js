function productRle(a, b) {
    const out = [];
    let i = 0, j = 0;
    let ra = a[0][1], rb = b[0][1];
    while (i < a.length && j < b.length) {
        const x = a[i][0], y = b[j][0];
        const take = Math.min(ra, rb);
        const value = x * y;
        if (out.length && out[out.length - 1][0] === value) {
            out[out.length - 1][1] += take;
        } else {
            out.push([value, take]);
        }
        ra -= take;
        rb -= take;
        if (ra === 0) {
            i++;
            if (i < a.length) ra = a[i][1];
        }
        if (rb === 0) {
            j++;
            if (j < b.length) rb = b[j][1];
        }
    }
    return out;
}
