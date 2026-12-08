function threeSumMulti(arr, target) {
    const count = new Array(101).fill(0);
    for (const x of arr) count[x]++;
    let total = 0;
    for (let a = 0; a <= 100; a++) {
        for (let b = a; b <= 100; b++) {
            const c = target - a - b;
            if (c < b || c > 100) continue;
            let ways;
            if (a === b && b === c) ways = count[a] * (count[a] - 1) * (count[a] - 2) / 6;
            else if (a === b) ways = count[a] * (count[a] - 1) / 2 * count[c];
            else if (b === c) ways = count[a] * (count[b] * (count[b] - 1) / 2);
            else ways = count[a] * count[b] * count[c];
            total += ways;
        }
    }
    return total % 1000000007;
}
