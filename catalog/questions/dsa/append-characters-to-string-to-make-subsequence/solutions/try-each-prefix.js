function appendCharacters(s, t) {
    // Looks for the letters of part in s, in order, from the front of s.
    const isSubsequence = (part) => {
        let found = 0;
        for (let i = 0; i < s.length && found < part.length; i++) {
            if (s[i] === part[found]) found++;
        }
        return found === part.length;
    };

    for (let length = t.length; length >= 0; length--) {
        const prefix = t.slice(0, length);
        if (isSubsequence(prefix)) return t.length - length;
    }
    return t.length;
}
