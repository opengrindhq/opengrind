function smallestNumber(pattern) {
    const out = [];
    const held = [];
    for (let i = 0; i <= pattern.length; i++) {
        const digit = i + 1;
        held.push(digit);
        if (i === pattern.length || pattern[i] === "I") {
            while (held.length > 0) {
                out.push(String(held.pop()));
            }
        }
    }
    return out.join("");
}
