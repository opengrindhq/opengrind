function calculateScore(instructions, values) {
    const n = instructions.length;
    const visited = new Array(n).fill(false);
    let score = 0;
    let i = 0;
    while (i >= 0 && i < n && !visited[i]) {
        visited[i] = true;
        if (instructions[i] === "add") {
            score += values[i];
            i++;
        } else {
            i += values[i];
        }
    }
    return score;
}
