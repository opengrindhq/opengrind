function kthCharacter(k, operations) {
    let word = "a";
    for (const operation of operations) {
        let copy = "";
        for (let letter of word) {
            if (operation === 1) letter = letter === "z" ? "a" : String.fromCharCode(letter.charCodeAt(0) + 1);
            copy += letter;
        }
        word += copy;  // the word is now twice as long
    }
    return word[k - 1];
}
