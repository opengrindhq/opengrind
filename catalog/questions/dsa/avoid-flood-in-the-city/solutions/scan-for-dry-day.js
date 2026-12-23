/**
 * @param {number[]} rains
 * @return {number[]}
 */
function avoidFlood(rains) {
    const n = rains.length;
    const ans = new Array(n).fill(-1);
    const used = new Array(n).fill(false);
    const lastRain = new Map();
    for (let day = 0; day < n; day++) {
        const lake = rains[day];
        if (lake === 0) continue;
        if (lastRain.has(lake)) {
            // The lake is full. Walk forward from its last rain and take the first dry day nobody has claimed yet.
            const last = lastRain.get(lake);
            let d = last + 1;
            while (d < day && (rains[d] !== 0 || used[d])) d++;
            if (d === day) return [];
            used[d] = true;
            ans[d] = lake;
        }
        lastRain.set(lake, day);
    }
    // A dry day nobody claimed gets a lake that never rains: any number above the largest one.
    let spare = 1;
    for (const r of rains) spare = Math.max(spare, r + 1);
    for (let spareDay = 0; spareDay < n; spareDay++) {
        if (rains[spareDay] === 0 && ans[spareDay] === -1) ans[spareDay] = spare;
    }
    return ans;
}
