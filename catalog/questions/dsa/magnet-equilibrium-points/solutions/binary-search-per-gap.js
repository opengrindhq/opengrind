function magnetEquilibria(positions) {
    const n = positions.length;
    const result = [];
    for (let i = 0; i + 1 < n; i++) {
        let lo = positions[i], hi = positions[i + 1];
        for (let it = 0; it < 50; it++) {
            const mid = (lo + hi) / 2;
            let left = 0, right = 0;
            for (let j = 0; j <= i; j++) left += 1 / (mid - positions[j]);
            for (let j = i + 1; j < n; j++) right += 1 / (positions[j] - mid);
            if (left > right) lo = mid; else hi = mid;
        }
        result.push((lo + hi) / 2);
    }
    return result;
}
