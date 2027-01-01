function convertWord(word) {
    let start = 0;
    while (start < word.length && !/[a-z]/i.test(word[start])) start++;
    let end = word.length;
    while (end > start && !/[a-z]/i.test(word[end - 1])) end--;
    const core = word.slice(start, end);
    let turned = core;
    let moved = 0;
    while (moved < turned.length && !"aeiou".includes(turned[0].toLowerCase())) {
        turned = turned.slice(1) + turned[0];
        moved++;
    }
    const suffix = moved === 0 ? "way" : "ay";
    const answer = word.slice(0, start) + turned + suffix + word.slice(end);
    return answer;
}
