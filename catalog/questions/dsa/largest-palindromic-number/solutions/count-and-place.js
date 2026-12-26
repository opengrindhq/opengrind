function largestPalindromic(num) {
    const counts = new Array(10).fill(0);
    for (const ch of num) {
        const digit = ch.charCodeAt(0) - 48;
        counts[digit]++;
    }
    // A pair puts one copy on each side, so the left half gets half of the copies, larger digits first.
    let left = "";
    for (let d = 9; d >= 1; d--) left += String(d).repeat(Math.floor(counts[d] / 2));
    // Pairs of zeros go in only when another digit already stands in front of them.
    const zeroPairs = Math.floor(counts[0] / 2);
    if (left.length > 0) left += "0".repeat(zeroPairs);
    // The middle takes one spare copy: the largest digit with an odd count.
    let middle = "";
    for (let d = 9; d >= 0; d--) {
        if (counts[d] % 2 === 1) {
            middle = String(d);
            break;
        }
    }
    if (left.length === 0) return middle !== "" ? middle : "0";
    const right = left.split("").reverse().join("");
    return left + middle + right;
}
