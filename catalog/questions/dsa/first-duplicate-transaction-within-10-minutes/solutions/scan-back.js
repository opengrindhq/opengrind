function firstDuplicateWithin(ids, times) {
    for (let j = 0; j < ids.length; j++) {
        for (let i = 0; i < j; i++) {
            const gap = times[j] - times[i];
            const repeat = ids[i] === ids[j] && gap <= 10;
            if (repeat) {
                return String(ids[j]);
            }
        }
    }
    return "NONE";
}
