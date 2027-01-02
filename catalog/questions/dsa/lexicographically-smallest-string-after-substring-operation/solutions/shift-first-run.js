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
    for (let end = start; end < n && chars[end] !== "a"; end++) {
        chars[end] = String.fromCharCode(chars[end].charCodeAt(0) - 1);
    }
    return chars.join("");
}
