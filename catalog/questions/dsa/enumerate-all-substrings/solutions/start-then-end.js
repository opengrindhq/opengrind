function allSubstrings(s) {
    const result = [];
    for (let start = 0; start < s.length; start++)
        for (let end = start + 1; end <= s.length; end++)
            result.push(s.slice(start, end));
    return result;
}
