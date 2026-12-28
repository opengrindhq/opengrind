/**
 * @param {string[]} creators
 * @param {string[]} ids
 * @param {number[]} views
 * @return {string[][]}
 */
function mostPopularCreator(creators, ids, views) {
    const total = new Map();
    const best = new Map(); // creator -> index of their best video
    for (let i = 0; i < creators.length; i++) {
        const creator = creators[i];
        const before = total.get(creator) || 0;
        total.set(creator, before + views[i]);
        if (!best.has(creator)) best.set(creator, i);
        const old = best.get(creator);
        // More views win. On equal views, the smaller id wins.
        if (views[i] > views[old] || (views[i] === views[old] && ids[i] < ids[old])) best.set(creator, i);
    }
    let top = 0;
    for (const viewsSum of total.values()) top = Math.max(top, viewsSum);
    const answer = [];
    for (const [name, viewsSum] of total) {
        const video = best.get(name);
        if (viewsSum === top) answer.push([name, ids[video]]);
    }
    return answer;
}
