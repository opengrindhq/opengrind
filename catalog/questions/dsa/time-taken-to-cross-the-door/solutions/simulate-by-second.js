function doorCrossingTimes(arrival, state) {
    const n = arrival.length;
    const queues = [[], []];
    const heads = [0, 0];
    const ans = new Array(n).fill(0);
    let t = 0, i = 0, served = 0;
    let lastDir = 1, lastTime = -2;
    const waiting = (d) => heads[d] < queues[d].length;
    while (served < n) {
        if (!waiting(0) && !waiting(1) && arrival[i] > t) t = arrival[i];
        while (i < n && arrival[i] <= t) {
            queues[state[i]].push(i);
            i++;
        }
        const first = lastTime === t - 1 ? lastDir : 1;
        const d = waiting(first) ? first : 1 - first;
        ans[queues[d][heads[d]++]] = t;
        served++;
        lastDir = d;
        lastTime = t;
        t++;
    }
    return ans;
}
