function rearrangeAlternating(arr) {
    const nonneg = [];
    const neg = [];
    for (const x of arr) {
        if (x >= 0) nonneg.push(x);
        else neg.push(x);
    }
    const out = [];
    let i = 0;
    while (i < nonneg.length && i < neg.length) {
        out.push(nonneg[i], neg[i]);
        i++;
    }
    for (let j = i; j < nonneg.length; j++) out.push(nonneg[j]);
    for (let j = i; j < neg.length; j++) out.push(neg[j]);
    return out;
}
