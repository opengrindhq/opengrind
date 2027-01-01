function radical(x) {
    let r = 1;
    for (let p = 2; p * p <= x; p++) {
        if (x % p === 0) {
            r *= p;
            while (x % p === 0) x /= p;
        }
    }
    return x > 1 ? r * x : r;
}

function countPairs(a, left, right) {
    const rads = a.map(radical);
    const answers = [];
    for (let q = 0; q < left.length; q++) {
        const cnt = new Map();
        let total = 0;
        for (let i = left[q]; i <= right[q]; i++) {
            const rad = rads[i];
            const same = cnt.get(rad) ?? 0;
            total += same;
            cnt.set(rad, same + 1);
        }
        answers.push(total);
    }
    return answers;
}
