function isTransformable(s, t) {
    const row = s.split("");
    for (let i = 0; i < t.length; i++) {
        const digit = t[i];
        let j = i;
        while (j < row.length && row[j] > digit) j++;
        if (j === row.length || row[j] !== digit) return false;
        row.splice(j, 1);
        row.splice(i, 0, digit);
    }
    return true;
}
