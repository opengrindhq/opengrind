function findSecret(words, master) {
    for (const w of words) {
        if (master.guess(w) === w.length) return;
    }
}
