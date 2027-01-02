function answerString(word, numFriends) {
    const n = word.length, others = numFriends - 1;
    let best = "";
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j <= n; j++) {
            const before = i, after = n - j;
            // A side with letters needs at least one friend, and every friend needs at least one letter.
            const fewest = (before > 0 ? 1 : 0) + (after > 0 ? 1 : 0);
            const most = before + after;
            if (fewest <= others && others <= most) {
                const piece = word.slice(i, j);
                if (piece > best) best = piece;
            }
        }
    }
    return best;
}
