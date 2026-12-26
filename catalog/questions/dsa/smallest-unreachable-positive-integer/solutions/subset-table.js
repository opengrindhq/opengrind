function smallestUnreachable(arr) {
    let total = 0;
    for (const a of arr) total += a;
    const can = new Array(total + 1).fill(false);
    can[0] = true;
    for (const a of arr) {
        // Go down from the total so each element is used at most once.
        for (let s = total; s >= a; s--) {
            if (can[s - a]) can[s] = true;
        }
    }
    let s = 1;
    while (s <= total && can[s]) s++;
    return s;
}
