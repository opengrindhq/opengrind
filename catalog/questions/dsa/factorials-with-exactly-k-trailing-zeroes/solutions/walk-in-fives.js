/**
 * @param {number} k
 * @return {number}
 */
function preimageSizeFZF(k) {
    let x = 0;
    let zeroes = 0;  // 0! to 4! end in no zeroes
    while (zeroes < k) {
        x += 5;  // the numbers in between bring no five
        let rest = x;
        let fives = 0;
        while (rest % 5 === 0) {
            rest /= 5;
            fives++;
        }
        zeroes += fives;
    }
    return zeroes === k ? 5 : 0;
}
