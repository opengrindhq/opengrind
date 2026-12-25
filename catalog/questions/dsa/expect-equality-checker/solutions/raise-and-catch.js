// The inner checker throws, as a test library would; a thin outer class turns each thrown error into its message.
class CheckFailed extends Error {}

class Checker {
    constructor(val) {
        this.val = val;
    }

    toBe(other) {
        if (this.val !== other) throw new CheckFailed("Not Equal");
        return true;
    }

    notToBe(other) {
        if (this.val === other) throw new CheckFailed("Equal");
        return true;
    }
}

class Expect {
    /**
     * @param {number} val
     */
    constructor(val) {
        this.checker = new Checker(val);
    }

    report(check, other) {
        try {
            return check.call(this.checker, other) ? "true" : "false";
        } catch (e) {
            if (!(e instanceof CheckFailed)) throw e;
            return e.message;
        }
    }

    /**
     * @param {number} other
     * @return {string}
     */
    toBe(other) {
        return this.report(this.checker.toBe, other);
    }

    /**
     * @param {number} other
     * @return {string}
     */
    notToBe(other) {
        return this.report(this.checker.notToBe, other);
    }
}
