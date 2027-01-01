// The digits position k may take, counting positions from 1.
function digitsAt(k) {
    if (k === 1) return [1, 4, 6, 8, 9];
    for (let i = 2; i < k; i++) if (k % i === 0) return [0, 1, 4, 6, 8, 9];
    return [2, 3, 5, 7];
}

function countSpecialDigitNumbers(d, e, f) {
    const MOD = 1000000007;
    // Write every allowed prefix of d - 1 digits. Before any digit there is one, the empty prefix.
    let prefixes = [0];
    for (let k = 1; k < d; k++) {
        const longer = [];
        for (const prefix of prefixes) {
            for (const digit of digitsAt(k)) longer.push(prefix * 10 + digit);
        }
        prefixes = longer;
    }
    // Finish each prefix with every digit the last position may take.
    const lastDigits = digitsAt(d);
    const remainders = [];
    let count = 0;
    for (const prefix of prefixes) {
        for (const digit of lastDigits) {
            const number = prefix * 10 + digit;
            remainders.push(number % e);
            if (number % e === f) count++;
        }
    }
    return count % MOD;
}
