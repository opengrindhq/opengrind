class BrowserHistory {
    constructor(homepage) {
        this.pages = [homepage];
        this.pos = 0;
    }

    visit(url) {
        // Copy the pages up to the current one, then add the new page after them.
        const kept = this.pages.slice(0, this.pos + 1);
        kept.push(url);
        this.pages = kept;
        this.pos++;
    }

    back(steps) {
        this.pos = Math.max(0, this.pos - steps);
        return this.pages[this.pos];
    }

    forward(steps) {
        this.pos = Math.min(this.pages.length - 1, this.pos + steps);
        return this.pages[this.pos];
    }
}
