function generateAbbreviations(word) {
    const result = [];
    const written = [];  // the pieces of the form so far, shared by every call
    const walk = (i, lastWasNumber) => {
        if (i === word.length) {
            const form = written.join("");
            result.push(form);
            return;
        }
        written.push(word[i]);  // keep this letter
        walk(i + 1, false);
        written.pop();
        if (!lastWasNumber) {  // two numbers in a row would read as one
            for (let end = i + 1; end <= word.length; end++) {
                const length = end - i;
                written.push(String(length));  // replace the run from i up to end
                walk(end, true);
                written.pop();
            }
        }
    };
    walk(0, false);
    return result;
}
