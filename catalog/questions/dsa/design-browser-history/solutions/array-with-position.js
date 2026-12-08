class BrowserHistory {
    constructor(homepage) {
        this.pages = [homepage];
        this.pos = 0;
    }

    visit(url) {
        // Cut off the pages ahead of the current one, then add the new page after it.
        this.pages.length = this.pos + 1;
        this.pages.push(url);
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
