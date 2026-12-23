function validPalindrome(s) {
    const readsSame = (lo, hi) => {
        while (lo < hi) {
            const a = s[lo], b = s[hi];
            if (a !== b) {
                return false; // the one removal is already used
            }
            lo++;
            hi--;
        }
        return true;
    };
    let left = 0, right = s.length - 1;
    while (left < right) {
        const first = s[left], last = s[right];
        if (first !== last) {
            // Only removing one of these two letters can help: drop the left one, or the right one.
            return readsSame(left + 1, right) || readsSame(left, right - 1);
        }
        left++;
        right--;
    }
    return true;
}
