function calculateScore(s) {
    const waiting = Array.from({ length: 26 }, () => []);
    let total = 0;
    for (let i = 0; i < s.length; i++) {
        const letter = s.charCodeAt(i) - 97;
        const mirror = 25 - letter;
        if (waiting[mirror].length > 0) {
            const j = waiting[mirror].pop();
            const distance = i - j;
            total += distance;
        } else {
            waiting[letter].push(i);
        }
    }
    return total;
}
