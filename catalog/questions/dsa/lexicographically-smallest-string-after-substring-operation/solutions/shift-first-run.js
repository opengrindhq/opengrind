function smallestString(s) {
    const chars = s.split("");
    const n = chars.length;
    let start = 0;
    while (start < n && chars[start] === "a") start++;
    if (start === n) {
        // Every letter is an a, so the last one is the cheapest to change, and it becomes a z.
        chars[n - 1] = "z";
        return chars.join("");
    }
    for (let i = start; i < n && chars[i] !== "a"; i++) {
        chars[i] = String.fromCharCode(chars[i].charCodeAt(0) - 1);
    }
    return chars.join("");
}
