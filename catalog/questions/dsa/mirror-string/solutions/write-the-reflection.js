function isMirror(s) {
    const mirror = "AHIMOTUVWXY"; // the letters that look the same in a mirror
    const reflection = [];
    for (let i = s.length - 1; i >= 0; i--) {
        const letter = s[i];
        if (!mirror.includes(letter)) return false;
        reflection.push(letter); // its mirror image is the same letter
    }
    return reflection.join("") === s;
}
