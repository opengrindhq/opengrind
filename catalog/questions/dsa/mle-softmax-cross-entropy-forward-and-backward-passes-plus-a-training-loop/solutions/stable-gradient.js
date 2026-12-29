function trainSoftmax(features, labels, classes, steps, rate) {
    const n = features.length;
    const d = features[0].length;
    const w = Array.from({ length: classes }, () => new Array(d).fill(0));
    const losses = [];
    for (let s = 0; s < steps; s++) {
        const slopeSum = gradientSum(features, labels, w);
        for (let c = 0; c < classes; c++)
            for (let k = 0; k < d; k++) w[c][k] -= rate * slopeSum[c][k] / n;
        losses.push(meanLoss(features, labels, w));
    }
    return losses;
}

function scores(w, x) {
    return w.map(row => row.reduce((sum, weight, k) => sum + weight * x[k], 0));
}

function gradientSum(features, labels, w) {
    const grad = w.map(row => new Array(row.length).fill(0));
    for (let i = 0; i < features.length; i++) {
        const x = features[i];
        const score = scores(w, x);
        const top = Math.max(...score);
        const power = score.map(s => Math.exp(s - top));
        const total = power.reduce((a, b) => a + b, 0);
        for (let c = 0; c < w.length; c++) {
            const share = power[c] / total;
            const truth = c === labels[i] ? 1 : 0;
            const error = share - truth;
            for (let k = 0; k < x.length; k++) grad[c][k] += error * x[k];
        }
    }
    return grad;
}

function meanLoss(features, labels, w) {
    let lossSum = 0;
    for (let i = 0; i < features.length; i++) {
        const score = scores(w, features[i]);
        const top = Math.max(...score);
        const below = score.map(s => s - top);
        const total = below.reduce((sum, b) => sum + Math.exp(b), 0); // the largest is e^0 = 1, so none overflows
        const gap = top - score[labels[i]]; // how far the true class is under the largest score
        const rowLoss = gap + Math.log(total);
        lossSum += rowLoss;
    }
    return lossSum / features.length;
}
