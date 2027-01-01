function colorTheArray(n, queries) {
    const colors = new Array(n).fill(0);
    // 1 when cells j and j + 1 both exist, both are colored and their colors match.
    const matched = (j) => (j >= 0 && j < n - 1 && colors[j] !== 0 && colors[j] === colors[j + 1]) ? 1 : 0;
    let samePairs = 0;
    const answer = [];
    for (const [index, color] of queries) {
        // Only the pairs that touch the painted cell can change: at most two.
        const lost = matched(index - 1) + matched(index);
        colors[index] = color;
        const gained = matched(index - 1) + matched(index);
        samePairs += gained - lost;
        answer.push(samePairs);
    }
    return answer;
}
