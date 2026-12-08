function checkPalindromeFormation(a, b) {
    return canMeet(a, b) || canMeet(b, a);
}

function canMeet(x, y) {
    let i = 0, j = x.length - 1;
    while (i < j && x[i] === y[j]) {
        i++;
        j--;
    }
    if (i >= j) return true;
    return isPalindrome(x, i, j) || isPalindrome(y, i, j);
}

function isPalindrome(s, i, j) {
    while (i < j) {
        if (s[i] !== s[j]) return false;
        i++;
        j--;
    }
    return true;
}
