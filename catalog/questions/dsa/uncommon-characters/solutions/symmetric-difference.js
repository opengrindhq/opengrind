function uncommonCharacters(s1, s2) {
    const in1 = new Array(26).fill(false);
    const in2 = new Array(26).fill(false);
    for (const letter of s1) in1[letter.charCodeAt(0) - 97] = true;
    for (const letter of s2) in2[letter.charCodeAt(0) - 97] = true;
    let result = '';
    for (let i = 0; i < 26; i++) {
        if (in1[i] !== in2[i]) result += String.fromCharCode(97 + i);
    }
    return result;
}
