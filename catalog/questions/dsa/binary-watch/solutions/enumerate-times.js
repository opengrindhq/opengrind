/**
 * @param {number} turnedOn
 * @return {string[]}
 */
function readBinaryWatch(turnedOn) {
    const ones = (x) => x.toString(2).replace(/0/g, '').length;
    const answer = [];
    for (let hour = 0; hour < 12; hour++) {
        for (let minute = 0; minute < 60; minute++) {
            if (ones(hour) + ones(minute) === turnedOn) {
                answer.push(`${hour}:${String(minute).padStart(2, '0')}`);
            }
        }
    }
    return answer;
}
