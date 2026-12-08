function modifyString(s) {
    const chars = s.split("");
    for (let i = 0; i < chars.length; i++) {
        if (chars[i] !== "?") continue;
        // A question mark on the right is not chosen yet, so it doesn't rule anything out.
        const left = i > 0 ? chars[i - 1] : "";
        const right = i + 1 < chars.length && chars[i + 1] !== "?" ? chars[i + 1] : "";
        chars[i] = ["a", "b", "c"].find((c) => c !== left && c !== right);
    }
    return chars.join("");
}
