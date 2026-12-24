function isFibonacci(n) {
    let term = 0, following = 1;
    while (term < n) {
        [term, following] = [following, term + following];
    }
    return term === n;
}
