function executeInstructions(n, startPos, s) {
    const answer = [];
    for (let i = 0; i < s.length; i++) {
        let row = startPos[0], col = startPos[1];
        let count = 0;
        for (let j = i; j < s.length; j++) {
            const move = s[j];
            if (move === "L") col--;
            else if (move === "R") col++;
            else if (move === "U") row--;
            else row++;
            const inside = row >= 0 && row < n && col >= 0 && col < n;
            if (!inside) break;
            count++;
        }
        answer.push(count);
    }
    return answer;
}
