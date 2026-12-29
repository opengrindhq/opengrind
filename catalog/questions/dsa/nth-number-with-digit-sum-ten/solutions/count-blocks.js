function nthNumber(n) {
    // ways[k][s]: strings of k digits (leading zeros allowed) whose digits add up to s
    const ways = [[1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0]];
    let place = n; // where the answer stands among the numbers not skipped yet
    let length = 1;
    while (true) {
        // The first digit d is 1 to 9; the other length - 1 digits add up to 10 - d.
        let count = 0;
        for (let d = 1; d <= 9; d++) count += ways[length - 1][10 - d];
        if (place <= count) break;
        place -= count;
        // The next row: put a digit d in front of a string that is one digit shorter.
        const row = new Array(11).fill(0);
        for (let s = 0; s <= 10; s++)
            for (let d = 0; d <= 9 && d <= s; d++)
                row[s] += ways[length - 1][s - d];
        ways.push(row);
        length++;
    }
    let digits = "";
    let rem = 10;
    for (let pos = 0; pos < length; pos++) {
        const left = length - pos - 1;
        const start = pos === 0 ? 1 : 0;
        for (let d = start; d <= 9 && d <= rem; d++) {
            const rest = rem - d; // what the digits after this one must add up to
            const block = ways[left][rest];
            if (place <= block) {
                digits += String(d);
                rem = rest;
                break;
            }
            place -= block;
        }
    }
    return digits;
}
