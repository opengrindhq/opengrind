function calculateScore(instructions, values) {
    const n = instructions.length;
    const visited = new Array(n).fill(false);
    let score = 0;
    let i = 0;
    while (i >= 0 && i < n && !visited[i]) {
        visited[i] = true;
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
