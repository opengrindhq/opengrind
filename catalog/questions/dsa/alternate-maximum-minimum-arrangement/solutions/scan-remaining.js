function rearrangeAlternate(arr) {
    const pool = arr.slice();  // the values not placed yet
    const out = [];
    let takeMax = true;
    while (pool.length > 0) {
        let pick = 0;
        for (let i = 1; i < pool.length; i++) {
            const better = takeMax ? pool[i] > pool[pick] : pool[i] < pool[pick];
            if (better) pick = i;
        }
        const value = pool.splice(pick, 1)[0];
        out.push(value);
        takeMax = !takeMax;
    }
    return out;
}
