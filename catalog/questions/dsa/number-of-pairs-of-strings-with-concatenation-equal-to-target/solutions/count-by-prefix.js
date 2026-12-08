function numOfPairs(nums, target) {
    const counts = new Map();
    for (const word of nums) counts.set(word, (counts.get(word) || 0) + 1);
    let total = 0;
    for (const word of nums) {
        if (target.length > word.length && target.startsWith(word)) {
            const rest = target.slice(word.length);
            total += counts.get(rest) || 0;
            if (rest === word) total -= 1;
        }
    }
    return total;
}
