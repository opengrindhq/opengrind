function smallestFromEach(s) {
    const n = s.length;
    const smallest = new Array(n + 1);
    smallest[n] = '{';  // sorts after every lowercase letter
    for (let j = n - 1; j >= 0; j--) {
        const later = smallest[j + 1];
        smallest[j] = s[j] < later ? s[j] : later;
    }
    return smallest;
}

function robotWithString(s) {
    const n = s.length;
    const suffixMin = smallestFromEach(s);
    const holding = [];
    const paper = [];
    for (let i = 0; i < n; i++) {
        const letter = s[i];
        const smallestLeft = suffixMin[i + 1];  // the smallest letter still to come
        holding.push(letter);
        while (holding.length > 0 && holding[holding.length - 1] <= smallestLeft) {
            paper.push(holding.pop());
        }
    }
    return paper.join('');
}
