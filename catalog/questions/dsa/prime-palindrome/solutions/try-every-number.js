/**
 * @param {number} n
 * @return {number}
 */
function primePalindrome(n) {
    let m = n;
    for (;;) {
        if (isPrime(m) && String(m) === String(m).split("").reverse().join("")) {
            return m;
        }
        m++;
    }
}

function isPrime(x) {
    if (x < 2) {
        return false;
    }
    for (let d = 2; d < x; d++) {
        if (x % d === 0) {
            return false;
        }
    }
    return true;
}
