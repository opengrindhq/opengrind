function doorCrossingTimes(arrival, state) {
    const n = arrival.length;
    const ans = new Array(n).fill(-1); // -1 until the person has crossed
    let served = 0;
    let lastDir = 1, lastTime = -2;
    let t = 0;
    while (served < n) {
        const previous = t - 1;
        const first = lastTime === previous ? lastDir : 1; // the direction the door favours
        const waiting = [];
        const sameWay = [];
        for (let i = 0; i < n; i++) {
            if (arrival[i] <= t && ans[i] === -1) {
                waiting.push(i);
                if (state[i] === first) sameWay.push(i);
            }
        }
        if (waiting.length > 0) {
            const person = sameWay.length > 0 ? sameWay[0] : waiting[0];
            ans[person] = t;
            served++;
            lastDir = state[person];
            lastTime = t;
        }
        t++;
    }
    return ans;
}
