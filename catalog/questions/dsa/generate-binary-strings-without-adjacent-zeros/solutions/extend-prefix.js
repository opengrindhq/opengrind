function validStrings(n) {
    const result = [];

    function extend(prefix) {
        if (prefix.length === n) {
            result.push(prefix);
            return;
        }
        extend(prefix + '1');
        // A zero may start the string or follow a one, never another zero.
        if (prefix === '' || prefix.endsWith('1')) {
            extend(prefix + '0');
        }
    }

    extend('');
    return result;
}
