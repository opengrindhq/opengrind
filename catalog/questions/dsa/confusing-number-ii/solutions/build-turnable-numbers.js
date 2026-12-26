function countConfusingNumbers(n) {
    const rotate = { 0: "0", 1: "1", 6: "9", 8: "8", 9: "6" };
    let count = 0;
    const pending = [1, 6, 8, 9].filter((x) => x <= n);
    while (pending.length > 0) {
        const x = pending.pop();
        let turnedText = "";
        for (const c of String(x)) turnedText = rotate[c] + turnedText;
        const turned = Number(turnedText);
        if (turned !== x) count++;
        for (const d of [0, 1, 6, 8, 9]) {
            if (x * 10 + d <= n) pending.push(x * 10 + d);
        }
    }
    return count;
}
