function isPalindrome(s) {
    const isCounted = (c) => /[a-z0-9]/i.test(c);
    let left = 0, right = s.length - 1;
    while (left < right) {
        const first = s[left].toLowerCase(), last = s[right].toLowerCase();
        if (!isCounted(first)) {
            left++; // only this end moves: the other hasn't met its partner yet
        } else if (!isCounted(last)) {
            right--;
        } else if (first !== last) {
            return false;
        } else {
            left++;
            right--;
        }
    }
    return true;
}
