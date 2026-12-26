function countConfusingNumbers(n) {
    const rotate = { 0: "0", 1: "1", 6: "9", 8: "8", 9: "6" };
    let count = 0;
    for (let x = 1; x <= n; x++) {
        const text = String(x);
        let canTurn = true;
        for (const c of text) {
            if (!(c in rotate)) canTurn = false;
        }
        if (canTurn) {
            let turnedText = "";
            for (const c of text) turnedText = rotate[c] + turnedText;
            const turned = Number(turnedText);
            if (turned !== x) count++;
        }
    }
    return count;
}
