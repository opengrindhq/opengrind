/**
 * @param {number[]} rains
 * @return {number[]}
 */
function avoidFlood(rains) {
    const n = rains.length;
    const dryDays = [];
    for (let day = 0; day < n; day++) {
        if (rains[day] === 0) dryDays.push(day);
    }
    const m = dryDays.length;
    const nextFree = Array.from({ length: m + 1 }, (_, k) => k);
    const ans = new Array(n).fill(-1);
    const lastRain = new Map();
    for (let day = 0; day < n; day++) {
        const lake = rains[day];
        if (lake === 0) continue;
        if (lastRain.has(lake)) {
            const last = lastRain.get(lake);
            // First dry index whose day is after the lake's last rain.
            let lo = 0, hi = m;
            while (lo < hi) {
                const mid = (lo + hi) >> 1;
                if (dryDays[mid] > last) hi = mid; else lo = mid + 1;
            }
            const first = lo;
            let k = first;
            while (nextFree[k] !== k) {
                nextFree[k] = nextFree[nextFree[k]];
                k = nextFree[k];
            }
            if (k === m || dryDays[k] > day) return [];
            nextFree[k] = k + 1;
            ans[dryDays[k]] = lake;
        }
        lastRain.set(lake, day);
    }
    let spare = 1;
    for (const r of rains) spare = Math.max(spare, r + 1);
    for (const spareDay of dryDays) {
        if (ans[spareDay] === -1) ans[spareDay] = spare;
    }
    return ans;
}
