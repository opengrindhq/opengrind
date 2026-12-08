function reverseVowels(s) {
    const chars = s.split("");
    const isVowel = (c) => "aeiouAEIOU".includes(c);
    let l = 0, r = chars.length - 1;
    while (l < r) {
        while (l < r && !isVowel(chars[l])) {
            l++;
        }
        while (l < r && !isVowel(chars[r])) {
            r--;
        }
        if (l < r) {
            [chars[l], chars[r]] = [chars[r], chars[l]];
            l++;
            r--;
        }
    }
    return chars.join("");
}
