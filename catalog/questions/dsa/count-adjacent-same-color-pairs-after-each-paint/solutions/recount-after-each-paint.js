function colorTheArray(n, queries) {
    const colors = new Array(n).fill(0);
    const answer = [];
    for (const [index, color] of queries) {
        colors[index] = color;
        // One entry for each pair (j, j + 1): 1 when both cells are colored and their colors match.
        const matches = [];
        for (let j = 0; j < n - 1; j++) {
            matches.push(colors[j] !== 0 && colors[j] === colors[j + 1] ? 1 : 0);
        }
        answer.push(matches.reduce((sum, match) => sum + match, 0));
    }
    return answer;
}
