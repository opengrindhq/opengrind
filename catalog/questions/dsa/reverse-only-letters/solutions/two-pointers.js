function reverseOnlyLetters(s) {
    const chars = s.split("");
    const isLetter = c => /[A-Za-z]/.test(c);
    let left = 0, right = chars.length - 1;
    while (left < right) {
        const first = chars[left], last = chars[right];
        if (!isLetter(first)) {
            left++;
        } else if (!isLetter(last)) {
            right--;
        } else {
            chars[left] = last;
            chars[right] = first;
            left++;
            right--;
        }
    }
    return chars.join("");
}
