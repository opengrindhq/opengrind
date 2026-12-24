function threeSumMulti(arr, target) {
    const copies = new Array(101).fill(0);
    for (const x of arr) copies[x]++;
    let total = 0;
    for (let a = 0; a <= 100; a++) {
        for (let b = a; b <= 100; b++) {
            const c = target - a - b;
            if (c < b || c > 100) continue;
            let ways;
            if (a === b && b === c) ways = copies[a] * (copies[a] - 1) * (copies[a] - 2) / 6;
            else if (a === b) ways = copies[a] * (copies[a] - 1) / 2 * copies[c];
            else if (b === c) ways = copies[a] * (copies[b] * (copies[b] - 1) / 2);
            else ways = copies[a] * copies[b] * copies[c];
            total += ways;
        }
    }
    return total % 1000000007;
}
