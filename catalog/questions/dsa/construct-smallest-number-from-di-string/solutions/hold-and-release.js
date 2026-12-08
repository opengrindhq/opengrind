function smallestNumber(pattern) {
    const out = [];
    const held = [];
    for (let i = 0; i <= pattern.length; i++) {
        held.push(i + 1);
        if (i === pattern.length || pattern[i] === "I") {
            while (held.length > 0) {
                out.push(String(held.pop()));
            }
        }
    }
    return out.join("");
}
