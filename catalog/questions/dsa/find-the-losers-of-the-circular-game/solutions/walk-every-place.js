/**
 * @param {number} n
 * @param {number} k
 * @return {number[]}
 */
function circularGameLosers(n, k) {
    const caught = [1];
    let holder = 1;
    for (let turn = 1; ; turn++) {
        const places = turn * k;
        for (let step = 0; step < places; step++) {
            holder++;
            if (holder > n) holder = 1;
        }
        if (caught.includes(holder)) break;
        caught.push(holder);
    }
    const losers = [];
    for (let friend = 1; friend <= n; friend++) {
        if (!caught.includes(friend)) losers.push(friend);
    }
    return losers;
}
