/**
 * @param {string} seq
 * @return {number[]}
 */
function maxDepthAfterSplit(seq) {
    let depth = 0; // pairs open right now
    const answer = [];
    for (const c of seq) {
        let level;
        if (c === "(") {
            level = depth; // pairs already open around it
            depth++;
        } else {
            depth--;
            level = depth; // pairs still open around it
        }
        const group = level % 2;
        answer.push(group);
    }
    return answer;
}
