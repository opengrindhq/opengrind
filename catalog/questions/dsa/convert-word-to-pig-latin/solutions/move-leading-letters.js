function convertWord(word) {
    let start = 0;
    while (start < word.length && !/[a-z]/i.test(word[start])) start++;
    let end = word.length;
    while (end > start && !/[a-z]/i.test(word[end - 1])) end--;
    const core = word.slice(start, end);
    let i = 0;
    while (i < core.length && !"aeiou".includes(core[i].toLowerCase())) i++;
    const suffix = i === 0 ? "way" : "ay";
    return word.slice(0, start) + core.slice(i) + core.slice(0, i) + suffix + word.slice(end);
}
