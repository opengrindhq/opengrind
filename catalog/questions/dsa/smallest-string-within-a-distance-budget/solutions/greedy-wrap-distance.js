function getSmallestString(s, k) {
    let out = "";
    for (const ch of s) {
        const c = ch.charCodeAt(0) - 97;
        // The cheaper way to reach 'a' from this letter, going round the loop the shorter way.
        const cost = Math.min(c, 26 - c);
        if (cost <= k) {
            out += "a";
            k -= cost;
        } else {
            // Too dear to reach 'a', so move down the alphabet by all the budget left.
            out += String.fromCharCode(97 + c - k);
            k = 0;
        }
    }
    return out;
}
