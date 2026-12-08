function areSentencesSimilar(sentence1, sentence2) {
    let a = sentence1.split(" ");
    let b = sentence2.split(" ");
    if (a.length > b.length) [a, b] = [b, a];
    const m = a.length;
    let front = 0;
    while (front < m && a[front] === b[front]) front++;
    let back = 0;
    while (back < m - front && a[m - 1 - back] === b[b.length - 1 - back]) back++;
    return front + back === m;
}
