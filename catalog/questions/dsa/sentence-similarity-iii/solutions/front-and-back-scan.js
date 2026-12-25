function areSentencesSimilar(sentence1, sentence2) {
    let a = sentence1.split(" ");
    let b = sentence2.split(" ");
    if (a.length > b.length) [a, b] = [b, a];
    // a is the shorter list. Match its words from the start, then the rest of them from the end.
    const m = a.length, n = b.length;
    let front = 0, back = 0;
    while (front < m) {
        const x = a[front], y = b[front];
        if (x !== y) break;
        front++;
    }
    const rest = m - front; // the words the end still has to match, so none is counted twice
    while (back < rest) {
        const i = m - 1 - back, j = n - 1 - back;
        const x = a[i], y = b[j];
        if (x !== y) break;
        back++;
    }
    return front + back === m;
}
