function mergeInPlace(first, second) {
    for (let i = 0; i < first.length; i++) {
        // The smallest value left is first[i] or the front of second.
        if (first[i] > second[0]) {
            let place = 0;
            [first[i], second[0]] = [second[0], first[i]];
            // Slide the value that came in until second is in order again.
            while (place + 1 < second.length && second[place] > second[place + 1]) {
                place++;
                [second[place - 1], second[place]] = [second[place], second[place - 1]];
            }
        }
    }
}
