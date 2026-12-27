/**
 * @param {number[][]} rooms
 * @param {number[][]} queries
 * @return {number[]}
 */
function closestRoom(rooms, queries) {
    const answers = [];
    for (const [preferred, need] of queries) {
        let answer = -1, bestDist = -1;
        for (const [roomId, size] of rooms) {
            if (size >= need) {
                const dist = Math.abs(roomId - preferred);
                if (answer === -1 || dist < bestDist || (dist === bestDist && roomId < answer)) {
                    answer = roomId;
                    bestDist = dist;
                }
            }
        }
        answers.push(answer);
    }
    return answers;
}
