function generateAbbreviations(word) {
    const result = [];
    const walk = (i, pieces, lastWasNumber) => {
        if (i === word.length) {
            result.push(pieces.join(""));
            return;
        }
        pieces.push(word[i]);
        walk(i + 1, pieces, false);
        pieces.pop();
        if (!lastWasNumber) {
            for (let end = i + 1; end <= word.length; end++) {
                pieces.push(String(end - i));
                walk(end, pieces, true);
                pieces.pop();
            }
        }
    };
    walk(0, [], false);
    return result;
}
