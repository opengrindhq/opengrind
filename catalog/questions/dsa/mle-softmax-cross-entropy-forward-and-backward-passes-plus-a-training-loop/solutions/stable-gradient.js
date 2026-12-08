function trainSoftmax(features, labels, classes, steps, rate) {
    const n = features.length;
    const d = features[0].length;
    const w = [];
    for (let c = 0; c < classes; c++) w.push(new Array(d).fill(0));
    const losses = [];
    for (let s = 0; s < steps; s++) {
        const grad = [];
        for (let c = 0; c < classes; c++) grad.push(new Array(d).fill(0));
        for (let i = 0; i < n; i++) {
            const x = features[i];
            const z = scores(w, x, classes, d);
            const m = Math.max(...z);
            const e = z.map(v => Math.exp(v - m));
            const total = e.reduce((a, b) => a + b, 0);
            for (let c = 0; c < classes; c++) {
                const err = e[c] / total - (c === labels[i] ? 1 : 0);
                for (let k = 0; k < d; k++) grad[c][k] += err * x[k];
            }
        }
        for (let c = 0; c < classes; c++)
            for (let k = 0; k < d; k++) w[c][k] -= rate * grad[c][k] / n;
        let lossSum = 0;
        for (let i = 0; i < n; i++) {
            const z = scores(w, features[i], classes, d);
            const m = Math.max(...z);
            const total = z.reduce((a, v) => a + Math.exp(v - m), 0);
            lossSum += m + Math.log(total) - z[labels[i]];
        }
        losses.push(lossSum / n);
    }
    return losses;
}

function scores(w, x, classes, d) {
    const z = [];
    for (let c = 0; c < classes; c++) {
        let v = 0;
        for (let k = 0; k < d; k++) v += w[c][k] * x[k];
        z.push(v);
    }
    return z;
}
