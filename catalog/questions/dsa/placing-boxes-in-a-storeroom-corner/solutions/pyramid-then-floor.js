/**
 * @param {number} n
 * @return {number}
 */
function minimumBoxes(n) {
    let k = 0;
    while ((k + 1) * (k + 2) * (k + 3) / 6 <= n) k++;
    let floorCount = k * (k + 1) / 2;
    let left = n - k * (k + 1) * (k + 2) / 6;

    let extra = 0;
    while ((extra + 1) * (extra + 2) / 2 <= left) extra++;
    left -= extra * (extra + 1) / 2;
    floorCount += extra;

    if (left > 0) floorCount++;
    return floorCount;
}
