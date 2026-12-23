function validPalindrome(s) {
    if (s === s.split("").reverse().join("")) {
        return true;
    }
    for (let i = 0; i < s.length; i++) {
        const rest = s.slice(0, i) + s.slice(i + 1);
        const backwards = rest.split("").reverse().join("");
        if (rest === backwards) {
            return true;
        }
    }
    return false;
}
