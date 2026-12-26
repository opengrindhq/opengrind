function generatePalindromes(s) {
    const found = new Set();
    const walk = (rest, chosen) => {
        if (rest.length === 0) {
            const backwards = [...chosen].reverse().join("");
            if (chosen === backwards) found.add(chosen);
            return;
        }
        for (let i = 0; i < rest.length; i++) {
            walk(rest.slice(0, i) + rest.slice(i + 1), chosen + rest[i]);
        }
    };
    walk(s, "");
    return [...found].sort();
}
