function calculateScore(instructions, values) {
    const n = instructions.length;
    const ran = [];
    let score = 0;
    let i = 0;
    while (i >= 0 && i < n) {
        let looks = 0;
        let repeat = false;
        for (const old of ran) {
            looks++;
            if (old === i) {
                repeat = true;
                break;
            }
        }
        if (repeat) break;
        ran.push(i);
        const action = instructions[i];
        const value = values[i];
        if (action === "add") {
            score += value;
            i++;
        } else {
            i += value;
        }
    }
    return score;
}
