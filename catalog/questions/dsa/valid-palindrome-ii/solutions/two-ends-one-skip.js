function validPalindrome(s) {
    const readsSameBetween = (l, r) => {
        while (l < r) {
            if (s[l] !== s[r]) {
                return false;
            }
            l++;
            r--;
        }
        return true;
    };
    let l = 0, r = s.length - 1;
    while (l < r && s[l] === s[r]) {
        l++;
        r--;
    }
    // One removal can only fix the first mismatch: drop the left letter or the right letter.
    return l >= r || readsSameBetween(l + 1, r) || readsSameBetween(l, r - 1);
}
