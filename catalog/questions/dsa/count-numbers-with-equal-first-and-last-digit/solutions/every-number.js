function countEqualEnds(low, high) {
    let count = 0;
    for (let x = low; x <= high; x++) {
        const s = String(x);
        if (s[0] === s[s.length - 1]) count += 1;
    }
    return count;
}
