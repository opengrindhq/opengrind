function canFormCircle(words) {
    const used = new Array(words.length).fill(false);
    const extend = (word, placed) => {
        const last = word[word.length - 1];
        if (placed === words.length) return last === words[0][0];  // the line must join back to its start
        for (let i = 0; i < words.length; i++) {
            const following = words[i];
            if (!used[i] && following[0] === last) {
                used[i] = true;
                if (extend(following, placed + 1)) return true;
                used[i] = false;
            }
        }
        return false;
    };
    used[0] = true;
    return extend(words[0], 1);
}
