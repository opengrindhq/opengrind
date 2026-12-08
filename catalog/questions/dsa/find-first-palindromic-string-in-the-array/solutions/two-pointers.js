function firstPalindrome(words) {
    for (const word of words) {
        let left = 0, right = word.length - 1;
        while (left < right && word[left] === word[right]) {
            left++;
            right--;
        }
        if (left >= right) return word;
    }
    return "";
}
