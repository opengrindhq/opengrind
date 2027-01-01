function convertWord(word) {
    let start = 0;
    while (start < word.length && !/[a-z]/i.test(word[start])) start++;
    let end = word.length;
    while (end > start && !/[a-z]/i.test(word[end - 1])) end--;
    const core = word.slice(start, end);
    let i = 0;
    while (i < core.length) {
        const letter = core[i];
        if ("aeiou".includes(letter.toLowerCase())) break;
        i++;
    }
    const suffix = i === 0 ? "way" : "ay";
    const front = core.slice(0, i);
    const rest = core.slice(i);
    const answer = word.slice(0, start) + rest + front + suffix + word.slice(end);
    return answer;
}
