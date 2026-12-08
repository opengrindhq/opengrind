function nthNumber(n) {
    const ways = [];
    for (let k = 0; k < 40; k++) ways.push(new Array(11).fill(0));
    ways[0][0] = 1;
    for (let k = 1; k < 40; k++)
        for (let s = 0; s <= 10; s++)
            for (let d = 0; d <= 9 && d <= s; d++)
                ways[k][s] += ways[k - 1][s - d];
    let length = 1;
    while (true) {
        let count = 0;
        for (let d = 1; d <= 9; d++) count += ways[length - 1][10 - d];
        if (n <= count) break;
        n -= count;
        length++;
    }
    let digits = "";
    let rem = 10;
    for (let pos = 0; pos < length; pos++) {
        const left = length - pos - 1;
        const start = pos === 0 ? 1 : 0;
        for (let d = start; d <= 9 && d <= rem; d++) {
            const c = ways[left][rem - d];
            if (n <= c) {
                digits += String(d);
                rem -= d;
                break;
            }
            n -= c;
        }
    }
    return digits;
}
