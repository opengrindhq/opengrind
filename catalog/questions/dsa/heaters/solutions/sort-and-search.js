/**
 * @param {number[]} houses
 * @param {number[]} heaters
 * @return {number}
 */
function findRadius(houses, heaters) {
    const sorted = [...heaters].sort((a, b) => a - b);
    let radius = 0;
    for (const house of houses) {
        let lo = 0, hi = sorted.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (sorted[mid] < house) lo = mid + 1;
            else hi = mid;
        }
        let nearest = Infinity;
        if (lo < sorted.length) nearest = sorted[lo] - house;
        if (lo > 0) nearest = Math.min(nearest, house - sorted[lo - 1]);
        radius = Math.max(radius, nearest);
    }
    return radius;
}
