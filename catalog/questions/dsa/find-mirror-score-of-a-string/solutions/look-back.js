function calculateScore(s) {
    const marked = new Array(s.length).fill(false);
    let total = 0;
    for (let i = 0; i < s.length; i++) {
        const letter = s.charCodeAt(i) - 97;
        const mirror = 25 - letter;
        let j = i - 1;
        while (j >= 0 && (marked[j] || s.charCodeAt(j) - 97 !== mirror)) {
            j--;
        }
        if (j >= 0) {
            const distance = i - j;
            marked[i] = true;
            marked[j] = true;
            total += distance;
        }
    }
    return total;
}
