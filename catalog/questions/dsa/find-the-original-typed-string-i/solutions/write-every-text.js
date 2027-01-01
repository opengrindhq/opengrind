function possibleStringCount(word) {
    const texts = [word]; // no mistake at all
    let start = 0;
    while (start < word.length) {
        let end = start;
        while (end < word.length && word[end] === word[start]) end++;
        const run = word.slice(start, end);
        const shorter = run.length - 1; // at least one letter of the run was meant
        for (let cut = 1; cut <= shorter; cut++) {
            texts.push(word.slice(0, start) + word.slice(start + cut));
        }
        start = end;
    }
    return texts.length;
}
