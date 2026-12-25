function areSentencesSimilar(sentence1, sentence2) {
    let a = sentence1.split(" ");
    let b = sentence2.split(" ");
    if (a.length > b.length) [a, b] = [b, a];
    // b is the longer list. Cutting one run of words out of it must leave a.
    const n = b.length;
    for (let i = 0; i <= n; i++) {
        for (let j = i; j <= n; j++) {
            const kept = b.slice(0, i).concat(b.slice(j));
            if (kept.length === a.length && kept.every((word, k) => word === a[k])) return true;
        }
    }
    return false;
}
