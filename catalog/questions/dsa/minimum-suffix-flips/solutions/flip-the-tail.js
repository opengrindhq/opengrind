function minFlips(target) {
    const n = target.length;
    const s = new Array(n).fill("0");
    let flips = 0;
    for (let i = 0; i < n; i++) {
        if (s[i] !== target[i]) {
            // Bits before i are right already, so only a flip starting at i can fix this one.
            for (let j = i; j < n; j++) {
                s[j] = s[j] === "0" ? "1" : "0";
            }
            flips++;
        }
    }
    return flips;
}
