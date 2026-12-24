function groupShifted(strings) {
    const groups = new Map();
    for (const word of strings) {
        const start = word.charCodeAt(0) - 97;
        const steps = [];
        for (const ch of word) {
            const place = ch.charCodeAt(0) - 97;
            const gap = place - start;
            const step = (gap + 26) % 26; // % keeps the minus sign in JavaScript, so add 26 first
            steps.push(step);
        }
        const key = steps.join(","); // the comma keeps 1, 11 apart from 11, 1
        if (!groups.has(key)) groups.set(key, []);
        groups.get(key).push(word);
    }
    return [...groups.values()];
}
