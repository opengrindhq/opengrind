function nearestPalindromic(n) {
    const isPalindrome = (s) => s === [...s].reverse().join("");
    const x = BigInt(n);
    let d = 1n;
    while (true) {
        const below = x - d;
        const above = x + d;
        const low = below.toString();
        const high = above.toString();
        // The smaller number first, so a tie goes to it.
        if (below >= 0n && isPalindrome(low)) return low;
        if (isPalindrome(high)) return high;
        d++;
    }
}
