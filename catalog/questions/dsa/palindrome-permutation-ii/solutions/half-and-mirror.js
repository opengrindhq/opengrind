function generatePalindromes(s) {
    const counts = new Map();
    for (const ch of s) counts.set(ch, (counts.get(ch) || 0) + 1);
    const half = new Map();
    let middle = "";
    let odd = 0;
    for (const [ch, count] of counts) {
        const pairs = Math.floor(count / 2);
        half.set(ch, pairs);
        if (count % 2 === 1) {
            odd++;
            middle = ch;
        }
    }
    const result = [];
    if (odd > 1) return result;
    const letters = [...half.keys()].sort();
    const target = Math.floor(s.length / 2);
    const left = [];
    const build = () => {
        if (left.length === target) {
            const right = [...left].reverse();
            const palindrome = left.join("") + middle + right.join("");
            result.push(palindrome);
            return;
        }
        const choices = letters.filter((ch) => half.get(ch) > 0);
        for (const ch of choices) {
            half.set(ch, half.get(ch) - 1);
            left.push(ch);
            build();
            left.pop();
            half.set(ch, half.get(ch) + 1);
        }
    };
    build();
    return result;
}
