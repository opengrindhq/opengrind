/**
 * @param {number} num
 * @return {number}
 */
function countEven(num) {
    let count = 0;
    for (let x = 1; x <= num; x++) {
        let digitSum = 0;
        for (let rest = x; rest > 0; rest = Math.floor(rest / 10)) {
            digitSum += rest % 10;
        }
        if (digitSum % 2 === 0) {
            count++;
        }
    }
    return count;
}
