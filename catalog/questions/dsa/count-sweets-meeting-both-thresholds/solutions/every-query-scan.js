function countSuitableSweets(sweet, expiry, queries) {
    const answers = [];
    for (const [x, y] of queries) {
        let count = 0;
        for (let i = 0; i < sweet.length; i++) {
            if (sweet[i] >= x && expiry[i] > y) count++;
        }
        answers.push(count);
    }
    return answers;
}
