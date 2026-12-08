function pairs(fn, z) {
    const out = [];
    for (let x = 1; x <= z; x++) {
        for (let y = 1; y <= z; y++) {
            if (fn.f(x, y) === z) out.push([x, y]);
        }
    }
    return out;
}
