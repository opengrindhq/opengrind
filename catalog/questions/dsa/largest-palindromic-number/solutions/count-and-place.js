function largestPalindromic(num) {
    const counts = new Array(10).fill(0);
    for (const ch of num) counts[ch.charCodeAt(0) - 48]++;
    let left = "";
    for (let d = 9; d >= 1; d--) left += String(d).repeat(Math.floor(counts[d] / 2));
    if (left.length > 0) left += "0".repeat(Math.floor(counts[0] / 2));
    let middle = "";
    for (let d = 9; d >= 0; d--) {
        if (counts[d] % 2 === 1) {
            middle = String(d);
            break;
        }
    }
    if (left.length === 0) return middle !== "" ? middle : "0";
    return left + middle + left.split("").reverse().join("");
}
