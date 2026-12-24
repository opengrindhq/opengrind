class BrowserHistory {
    constructor(homepage) {
        this.current = homepage;
        // The nearest page is on top of each stack.
        this.behind = [];
        this.ahead = [];
    }

    visit(url) {
        this.behind.push(this.current);
        this.current = url;
        this.ahead = [];
    }

    back(steps) {
        const moves = Math.min(steps, this.behind.length);
        for (let i = 0; i < moves; i++) {
            this.ahead.push(this.current);
            this.current = this.behind.pop();
        }
        return this.current;
    }

    forward(steps) {
        const moves = Math.min(steps, this.ahead.length);
        for (let i = 0; i < moves; i++) {
            this.behind.push(this.current);
            this.current = this.ahead.pop();
        }
        return this.current;
    }
}
