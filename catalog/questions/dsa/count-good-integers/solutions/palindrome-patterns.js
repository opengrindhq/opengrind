// Every n-digit palindrome divisible by k. The first half decides the rest.
function kPalindromes(n, k) {
    const half = Math.floor((n + 1) / 2);
    const found = [];
    for (let first = 10 ** (half - 1); first < 10 ** half; first++) {
        const s = String(first);
        const back = s.slice(0, Math.floor(n / 2));
        const palindrome = s + back.split('').reverse().join('');
        if (Number(palindrome) % k === 0) found.push(palindrome);
    }
    return found;
}

function factorial(m) {
    let result = 1;
    for (let i = 2; i <= m; i++) result *= i;
    return result;
}

// How many different orders these digits have. Equal digits can trade places unseen.
function arrangements(digits) {
    let result = factorial(digits.length);
    for (const d of '0123456789') result /= factorial(digits.split(d).length - 1);
    return result;
}

/**
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function countGoodIntegers(n, k) {
    const numbers = new Map();
    let total = 0;
    for (const palindrome of kPalindromes(n, k)) {
        const digits = palindrome.split('').sort().join('');
        if (numbers.has(digits)) continue;
        const orders = arrangements(digits);
        // Sorted digits start with their smallest. With a 0 fixed in front, the rest can take any order.
        const zeroFirst = digits[0] === '0' ? arrangements(digits.slice(1)) : 0;
        numbers.set(digits, orders - zeroFirst);
        total += orders - zeroFirst;
    }
    return total;
}
