function isPalindrome(s) {
    const isCounted = (c) => /[a-z0-9]/i.test(c);
    let left = 0, right = s.length - 1;
    while (left < right) {
        if (!isCounted(s[left])) {
            left++;
        } else if (!isCounted(s[right])) {
            right--;
        } else if (s[left].toLowerCase() !== s[right].toLowerCase()) {
            return false;
        } else {
            left++;
            right--;
        }
    }
    return true;
}
