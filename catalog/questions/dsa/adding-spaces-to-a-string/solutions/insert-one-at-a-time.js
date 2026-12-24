function addSpaces(s, spaces) {
    let result = s;
    for (let offset = 0; offset < spaces.length; offset++) {
        const position = spaces[offset];
        // Each earlier space made the string one longer, so the position moves right by that many.
        const at = position + offset;
        result = result.slice(0, at) + " " + result.slice(at);
    }
    return result;
}
