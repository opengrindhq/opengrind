function findLucky(arr) {
    let best = -1;
    for (const x of arr) {
        if (x > best) {
            let count = 0;
            for (const y of arr) {
                if (y === x) count++;
            }
            if (count === x) best = x;
        }
    }
    return best;
}
