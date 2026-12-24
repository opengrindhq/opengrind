function minExtraChar(s, dictionary) {
    const words = new Set(dictionary);

    // The fewest extra letters from position i to the end, trying every choice, with no saved answers.
    function fewestFrom(i) {
        if (i === s.length) {
            return 0;
        }
        const rest = fewestFrom(i + 1);  // leave this one letter over
        const leave = rest + 1;
        let result = leave;
        for (let end = i + 1; end <= s.length; end++) {
            const piece = s.slice(i, end);  // or take a word that starts here
            if (words.has(piece)) {
                const take = fewestFrom(end);
                result = Math.min(result, take);
            }
        }
        return result;
    }

    return fewestFrom(0);
}
