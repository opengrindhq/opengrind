class Succession {
    constructor(kingName) {
        this.king = kingName;
        this.children = new Map();  // each parent's children, in birth order
        this.dead = new Set();
    }

    birth(parentName, childName) {
        if (!this.children.has(parentName)) this.children.set(parentName, []);
        this.children.get(parentName).push(childName);
    }

    death(name) {
        this.dead.add(name);
    }

    getInheritanceOrder() {
        const order = [];
        const stack = [this.king];
        while (stack.length > 0) {
            const name = stack.pop();
            if (!this.dead.has(name)) order.push(name);
            const kids = this.children.get(name) || [];
            // Reversed, so the eldest child is on top of the stack and is walked first.
            for (let i = kids.length - 1; i >= 0; i--) stack.push(kids[i]);
        }
        return order;
    }
}
