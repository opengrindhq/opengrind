/**
 * @param {number[]} nums
 * @return {number}
 */
function maximizeGreatness(nums) {
    const a = [...nums].sort((x, y) => x - y);
    let waiting = 0, wins = 0;
    for (const value of a) {
        const target = a[waiting];
        if (value > target) {
            waiting++;
            wins++;
        }
    }
    return wins;
}
