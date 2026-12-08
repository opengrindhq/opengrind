/**
 * @param {number[]} cost
 * @return {number[]}
 */
function minCosts(cost) {
    const answer = [];
    let best = cost[0];
    for (const fee of cost) {
        best = Math.min(best, fee);
        answer.push(best);
    }
    return answer;
}
