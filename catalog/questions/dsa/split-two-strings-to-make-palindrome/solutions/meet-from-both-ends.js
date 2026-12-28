function checkPalindromeFormation(a, b) {
    return canMeet(a, b) || canMeet(b, a);
}

// x gives the left piece and y gives the right piece.
function canMeet(x, y) {
    let i = 0, j = x.length - 1;
    while (i < j) {
        const left = x[i], right = y[j];
        if (left !== right) {
            // No cut may use both letters, so the middle comes whole from x or whole from y.
            return isPalindrome(x, i, j) || isPalindrome(y, i, j);
        }
        i++;
        j--;
    }
    return true;
}

function isPalindrome(s, lo, hi) {
    while (lo < hi) {
        const first = s[lo], last = s[hi];
        if (first !== last) return false;
        lo++;
        hi--;
    }
    return true;
}
