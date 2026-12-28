function getSmallestString(s, k) {
    let out = "";
    for (const ch of s) {
        const down = ch.charCodeAt(0) - 97; // steps to 'a' back through the alphabet
        const up = 26 - down; // steps to 'a' forward, past 'z'
        const cost = Math.min(down, up);
        if (cost <= k) {
            out += "a";
            k -= cost;
        } else {
            // 'a' is out of reach both ways, so go back by all the budget left.
            const lowest = down - k;
            out += String.fromCharCode(97 + lowest);
            k = 0;
        }
    }
    return out;
}
