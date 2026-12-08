/**
 * @param {string} left
 * @param {string} right
 * @return {number}
 */
function superpalindromesInRange(left, right) {
    // Squares reach 10^18, past what a plain number holds exactly, so the squares are BigInts.
    const low = BigInt(left), high = BigInt(right);
    let count = 0;
    // A root with 9 digits or fewer is enough: its square has at most 18 digits.
    for (const root of palindromesUpTo(1000000000)) {
        const square = BigInt(root) * BigInt(root);
        if (square > high) break;
        if (square >= low && isPalindrome(square.toString())) count++;
    }
    return count;
}

function isPalindrome(s) {
    return s === [...s].reverse().join('');
}

// Every palindrome up to the limit, sorted. Each one is a first half mirrored, in even or odd length.
function palindromesUpTo(limit) {
    const found = [];
    for (let half = 1; half < 100000; half++) {
        const s = String(half);
        const reversed = [...s].reverse().join('');
        for (const p of [s + reversed, s + reversed.slice(1)]) {
            const v = Number(p);
            if (v <= limit) found.push(v);
        }
    }
    found.sort((a, b) => a - b);
    return found;
}
