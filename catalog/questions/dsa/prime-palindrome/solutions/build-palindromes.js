/**
 * @param {number} n
 * @return {number}
 */
function primePalindrome(n) {
    // A palindrome with an even number of digits is a multiple of 11, so 11 is the only prime one.
    for (const prime of [2, 3, 5, 7, 11]) {
        if (prime >= n) {
            return prime;
        }
    }
    let digits = String(n).length;
    if (digits % 2 === 0) {
        digits++;
    }
    for (;;) {
        const size = (digits + 1) >> 1;
        const low = 10 ** (size - 1);
        for (let half = low; half < low * 10; half++) {
            const text = String(half);
            const mirror = text.slice(0, -1).split("").reverse().join("");
            const candidate = Number(text + mirror);
            if (candidate >= n && isPrime(candidate)) {
                return candidate;
            }
        }
        digits += 2;
    }
}

function isPrime(x) {
    if (x < 2 || x % 2 === 0) {
        return x === 2;
    }
    for (let d = 3; d * d <= x; d += 2) {
        if (x % d === 0) {
            return false;
        }
    }
    return true;
}
