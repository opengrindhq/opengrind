// Moves to the next distinct arrangement in increasing order, or returns false after the last one.
function nextArrangement(digits) {
    let i = digits.length - 2;
    while (i >= 0 && digits[i] >= digits[i + 1]) i--;
    if (i < 0) return false;
    let j = digits.length - 1;
    while (digits[j] <= digits[i]) j--;
    [digits[i], digits[j]] = [digits[j], digits[i]];
    for (let a = i + 1, b = digits.length - 1; a < b; a++, b--) {
        [digits[a], digits[b]] = [digits[b], digits[a]];
    }
    return true;
}

function countBalancedPermutations(num) {
    const MOD = 1000000007;
    const digits = Array.from(num, Number).sort((a, b) => a - b);
    let found = 0;
    do {
        let evenSum = 0, oddSum = 0;
        for (let i = 0; i < digits.length; i++) {
            if (i % 2 === 0) evenSum += digits[i];
            else oddSum += digits[i];
        }
        if (evenSum === oddSum) found = (found + 1) % MOD;
    } while (nextArrangement(digits));
    return found;
}
