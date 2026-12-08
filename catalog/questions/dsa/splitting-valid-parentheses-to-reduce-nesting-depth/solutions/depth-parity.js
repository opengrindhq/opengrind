/**
 * @param {string} seq
 * @return {number[]}
 */
function maxDepthAfterSplit(seq) {
    const answer = [];
    let depth = 0;
    for (const c of seq) {
        if (c === "(") {
            answer.push(depth % 2);
            depth++;
        } else {
            depth--;
            answer.push(depth % 2);
        }
    }
    return answer;
}
