class Bank {
    /**
     * @param {number[]} balance
     */
    constructor(balance) {
        this.balance = balance.slice();
    }

    exists(account) {
        return account >= 1 && account <= this.balance.length;
    }

    /**
     * @param {number} account1
     * @param {number} account2
     * @param {number} money
     * @return {boolean}
     */
    transfer(account1, account2, money) {
        if (!this.exists(account1) || !this.exists(account2)) return false;
        // Account numbers start at 1 and list positions at 0.
        const source = account1 - 1;
        const target = account2 - 1;
        if (this.balance[source] < money) return false;
        // Every check has passed, so both changes can be made.
        this.balance[source] -= money;
        this.balance[target] += money;
        return true;
    }

    /**
     * @param {number} account
     * @param {number} money
     * @return {boolean}
     */
    deposit(account, money) {
        if (!this.exists(account)) return false;
        const index = account - 1;
        this.balance[index] += money;
        return true;
    }

    /**
     * @param {number} account
     * @param {number} money
     * @return {boolean}
     */
    withdraw(account, money) {
        if (!this.exists(account)) return false;
        const index = account - 1;
        if (this.balance[index] < money) return false;
        this.balance[index] -= money;
        return true;
    }
}
