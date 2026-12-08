function orderlyQueue(s, k) {
    if (k >= 2) {
        return s.split("").sort().join("");
    }
    let best = s;
    for (let i = 1; i < s.length; i++) {
        const rotated = s.slice(i) + s.slice(0, i);
        if (rotated < best) best = rotated;
    }
    return best;
}
