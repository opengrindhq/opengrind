function findCity(ranges, ip) {
    // Multiply instead of shifting: shifts work on signed 32-bit values.
    const toNumber = (address) => {
        const parts = address.split(".");
        let value = 0;
        for (const part of parts) {
            value = value * 256 + Number(part);
        }
        return value;
    };
    const rows = ranges.map(([start, end, city]) => [toNumber(start), toNumber(end), city]);
    rows.sort((a, b) => a[0] - b[0]);
    const target = toNumber(ip);
    // Find the last range that starts at or before the target.
    let low = 0, high = rows.length - 1, found = -1;
    while (low <= high) {
        const mid = (low + high) >> 1;
        if (rows[mid][0] <= target) {
            found = mid;
            low = mid + 1;
        } else {
            high = mid - 1;
        }
    }
    if (found >= 0 && target <= rows[found][1]) {
        return rows[found][2];
    }
    return "";
}
