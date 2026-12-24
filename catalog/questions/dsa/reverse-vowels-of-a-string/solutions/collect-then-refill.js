function reverseVowels(s) {
    const isVowel = (c) => "aeiouAEIOU".includes(c);
    const backwards = s.split("").filter(isVowel);
    backwards.reverse();
    const out = [];
    let k = 0;
    for (let i = 0; i < s.length; i++) {
        const c = s[i];
        if (isVowel(c)) {
            out.push(backwards[k]);
            k++;
        } else {
            out.push(c);
        }
    }
    return out.join("");
}
