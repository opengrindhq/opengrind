function robotWithString(s) {
    const n = s.length;
    const suffixMin = new Array(n + 1);
    suffixMin[n] = '{';  // sorts after every lowercase letter
    for (let i = n - 1; i >= 0; i--) suffixMin[i] = s[i] < suffixMin[i + 1] ? s[i] : suffixMin[i + 1];
    const holding = [];
    const paper = [];
    for (let i = 0; i < n; i++) {
        holding.push(s[i]);
        while (holding.length > 0 && holding[holding.length - 1] <= suffixMin[i + 1]) {
            paper.push(holding.pop());
        }
    }
    return paper.join('');
}
