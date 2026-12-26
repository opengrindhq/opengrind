function reversePrefix(word, ch) {
    // The part to reverse ends at the first ch. -1 means none was found.
    let end = -1;
    for (let i = 0; i < word.length; i++) {
        const letter = word[i];
        if (letter === ch) {
            end = i;
            break;
        }
    }
    if (end === -1) {
        return word;
    }

    const letters = word.split("");
    let left = 0, right = end;
    while (left < right) {
        const first = letters[left], last = letters[right];
        letters[left] = last;
        letters[right] = first;
        left++;
        right--;
    }
    return letters.join("");
}
