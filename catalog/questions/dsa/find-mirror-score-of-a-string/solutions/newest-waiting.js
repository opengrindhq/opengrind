function calculateScore(s) {
    const waiting = Array.from({ length: 26 }, () => []);
    let total = 0;
    for (let i = 0; i < s.length; i++) {
        const letter = s.charCodeAt(i) - 97;
        const mirror = 25 - letter;
        if (waiting[mirror].length > 0) {
            total += i - waiting[mirror].pop();
        } else {
            waiting[letter].push(i);
        }
    }
    return total;
}
