function sortBiotonic(values) {
    let left = 0, right = values.length - 1;
    const out = [];
    while (left <= right) {
        if (values[left] <= values[right]) out.push(values[left++]);
        else out.push(values[right--]);
    }
    return out;
}
