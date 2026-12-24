function reverseVowels(s) {
    const chars = s.split("");
    const isVowel = (c) => "aeiouAEIOU".includes(c);
    let left = 0, right = chars.length - 1;
    while (left < right) {
        while (left < right && !isVowel(chars[left])) {
            left++;
        }
        while (left < right && !isVowel(chars[right])) {
            right--;
        }
        if (left < right) {
            const first = chars[left], last = chars[right];
            chars[left] = last;
            chars[right] = first;
            left++;
            right--;
        }
    }
    return chars.join("");
}
