function makeAntiPalindrome(s) {
    const n = s.length, m = n >> 1;
    const count = new Array(26).fill(0);
    for (const ch of s) count[ch.charCodeAt(0) - 97]++;
    if (count.some(c => c > m)) return "-1";
    const front = s.split("").sort().slice(0, m);
    const leftOver = count.slice();         // letters still to place in the back
    const facing = new Array(26).fill(0);   // open pairs with this letter in front
    for (const ch of front) { leftOver[ch.charCodeAt(0) - 97]--; facing[ch.charCodeAt(0) - 97]++; }
    const back = new Array(m).fill("a");    // back[p] faces front[p], so the back reads from p = m - 1 down
    for (let p = m - 1; p >= 0; p--) {
        const mirror = front[p].charCodeAt(0) - 97;
        // After this pair, p pairs are open. A letter that needs more than p of them has to go here.
        const mustGo = [];
        for (let c = 0; c < 26; c++) if (leftOver[c] + facing[c] > p) mustGo.push(c);
        for (let letter = 0; letter < 26; letter++) {
            if (leftOver[letter] === 0 || letter === mirror) continue;
            if (mustGo.every(c => c === letter || c === mirror)) {
                back[p] = String.fromCharCode(97 + letter);
                leftOver[letter]--;
                facing[mirror]--;
                break;
            }
        }
    }
    return front.join("") + back.reverse().join("");
}
