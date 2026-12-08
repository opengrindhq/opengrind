function answerString(word, numFriends) {
    if (numFriends === 1) return word;
    const n = word.length, longest = n - numFriends + 1;
    let best = "";
    for (let i = 0; i < n; i++) {
        const piece = word.slice(i, i + longest);
        if (piece > best) best = piece;
    }
    return best;
}
