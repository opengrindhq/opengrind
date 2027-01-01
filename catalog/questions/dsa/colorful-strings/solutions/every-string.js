function countStrings(n, r, b, g) {
    const letters = "RBG";
    let endings = 1; // ways to fill the places after the first
    for (let i = 1; i < n; i++) {
        endings *= 3;
    }
    let total = 0;
    for (const first of letters) {
        let kept = 0; // strings with this first letter that have enough of every letter
        for (let code = 0; code < endings; code++) {
            let s = first;
            let rest = code; // each base-3 digit picks one letter
            for (let i = 1; i < n; i++) {
                s += letters[rest % 3];
                rest = Math.floor(rest / 3);
            }
            let red = 0, blue = 0, green = 0;
            for (const letter of s) {
                if (letter === "R") red++;
                else if (letter === "B") blue++;
                else green++;
            }
            if (red >= r && blue >= b && green >= g) {
                kept++;
            }
        }
        total += kept;
    }
    return total;
}
