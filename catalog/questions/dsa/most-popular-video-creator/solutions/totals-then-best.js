/**
 * @param {string[]} creators
 * @param {string[]} ids
 * @param {number[]} views
 * @return {string[][]}
 */
function mostPopularCreator(creators, ids, views) {
    const total = new Map();
    // For each creator, the index of their best video: most views, then the smallest id.
    const bestIndex = new Map();
    for (let i = 0; i < creators.length; i++) {
        total.set(creators[i], (total.get(creators[i]) || 0) + views[i]);
        const b = bestIndex.get(creators[i]);
        if (b === undefined || views[i] > views[b] || (views[i] === views[b] && ids[i] < ids[b])) {
            bestIndex.set(creators[i], i);
        }
    }
    let top = 0;
    for (const t of total.values()) top = Math.max(top, t);
    const answer = [];
    for (const [creator, t] of total) {
        if (t === top) answer.push([creator, ids[bestIndex.get(creator)]]);
    }
    return answer;
}
