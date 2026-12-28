// How many 1 bits a mask has: each pass clears its lowest one.
function countBits(mask) {
    let count = 0;
    while (mask) {
        mask &= mask - 1;
        count++;
    }
    return count;
}

function canSplit(s) {
    let total = 0;
    for (const ch of s) total ^= 1 << (ch.charCodeAt(0) - 97);
    let prefix = 0;
    for (let cut = 1; cut < s.length; cut++) {
        const moved = s[cut - 1];
        prefix ^= 1 << (moved.charCodeAt(0) - 97);
        const suffix = total ^ prefix;
        const leftOdd = countBits(prefix);
        const rightOdd = countBits(suffix);
        if (leftOdd <= 2 && rightOdd <= 2) return true;
    }
    return false;
}
