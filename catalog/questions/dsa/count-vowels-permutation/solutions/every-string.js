function countVowelPermutation(n) {
    const MOD = 1000000007;
    const vowels = "aeiou";
    const allowedNext = { a: "e", e: "ai", i: "aeou", o: "iu", u: "a" };
    const word = new Array(n);

    function isAllowed() {
        for (let k = 0; k + 1 < n; k++) {
            if (!allowedNext[word[k]].includes(word[k + 1])) return false;
        }
        return true;
    }

    // Fills every place from k on in every way, and counts the full strings that keep the rules.
    function countRest(k) {
        if (k === n) return isAllowed() ? 1 : 0;
        let count = 0;
        for (const letter of vowels) {
            word[k] = letter;
            count += countRest(k + 1);
        }
        return count;
    }

    let count = 0;
    for (const first of vowels) {
        word[0] = first;
        count += countRest(1);
    }
    const total = count % MOD;
    return total;
}
