function numOfPairs(nums, target) {
    const counts = new Map();
    for (const text of nums) counts.set(text, (counts.get(text) || 0) + 1);
    let total = 0;
    for (const word of nums) {
        if (target.length > word.length && target.startsWith(word)) {
            const rest = target.slice(word.length);
            const copies = counts.get(rest) || 0;
            let partners = copies;
            if (rest === word) partners -= 1;  // a position cannot pair with itself
            total += partners;
        }
    }
    return total;
}
