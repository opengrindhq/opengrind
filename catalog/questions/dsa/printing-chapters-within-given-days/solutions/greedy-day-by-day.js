function canPrintAll(chapters, limit, days) {
    let used = 1;
    let current = 0;
    for (const pages of chapters) {
        if (pages > limit) return false;
        if (current + pages > limit) {
            used++;
            current = 0;
        }
        current += pages;
    }
    return used <= days;
}
