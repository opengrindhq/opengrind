function stripSuffixes(text) {
    const endings = ['ing', 'ed', 'ly'];
    return text.split(' ').map(word => {
        for (const ending of endings) {
            if (word.length > ending.length && word.endsWith(ending)) {
                return word.slice(0, word.length - ending.length);
            }
        }
        return word;
    }).join(' ');
}
