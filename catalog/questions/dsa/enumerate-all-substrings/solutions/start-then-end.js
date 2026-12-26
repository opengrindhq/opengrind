function allSubstrings(s) {
    const result = [];
    for (let start = 0; start < s.length; start++)
        for (let end = start + 1; end <= s.length; end++) { // end is the position just after the last letter
            const substring = s.slice(start, end);
            result.push(substring);
        }
    return result;
}
